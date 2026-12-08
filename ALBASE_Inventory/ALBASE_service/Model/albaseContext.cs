using Npgsql;

using System;
using System.Data;
using System.IO;

namespace ALBASE_service.Model
{
    enum ProjectStatus : int
    {
        Active = 1,
        Warranty = 2,
        Closed = 3,
        Frozen = 4,
        Test = 5,
        Lost = 6,
        Cancelled = 7,
        Order = 8,
        Pattern = 9,
        LostForALT = 10
    }

    class Connection : IDisposable
    {
        private const int RowCountStep = 1000;
        private readonly NpgsqlConnection cn;
        private readonly object obj = new object();
        const string ConnectionString = "host=127.0.0.1;Database=albase;Username=postgres;Port=5432;Password=123456789;Persist Security Info=True";

        public Connection()
        {
            cn = new NpgsqlConnection(ConnectionString);
            cn.Open();
        }

        public void CheckProjects()
        {
            CheckProjectsWarranty();
            CheckProjectsActive();
            CheckIsLast();
            CheckSanctions();
        }

        private void CheckSanctions()
        {
            try
            {
                RecordEntry($"DELETE sanctions alarms.");
                var sql = "DELETE FROM alarms WHERE userid=23;";
                var cmd = new NpgsqlCommand(sql, cn);
                cmd.CommandTimeout = 30;
                var n = cmd.ExecuteNonQuery();
                RecordEntry($"DELETE sanctions alarms completed. {n} rows deleted.");

                sql = "SELECT DISTINCT c.clientid, c.client_name1,MAX(d.doc_date) AS doc_date, MAX(o.modify_date) AS modify" +
                                   " FROM offer2 AS o LEFT JOIN clients AS c ON o.customerid = c.clientid " +
                                   " LEFT JOIN client_docs AS d ON c.clientid = d.clientid " +
                                   " GROUP BY c.clientid, c.client_name1 " +
                                   " HAVING MAX(o.modify_date) > CURRENT_DATE - 30 AND " +
                                   " ( MAX(d.doc_date) is NULL OR MAX(d.doc_date) < CURRENT_DATE - 365);";

                cmd = new NpgsqlCommand(sql, cn);
                var da = new NpgsqlDataAdapter();
                var dt = new DataTable();

                da.SelectCommand = cmd;
                da.Fill(dt);
                RecordEntry($"CheckSanctions - filled rows {dt.Rows.Count}.");

                foreach (DataRow row in dt.Rows)
                {
                    RecordEntry($"Row - {row["clientid"]}.");
                    string name = row["client_name1"].ToString();
                    if (name.Length > 100) name = name.Substring(0, 100);
                    var sql2 = "INSERT INTO alarms (description,userid,complete,alarm_date,tableid,rowid)" +
                          " VALUES ('" + name + "',23,false,CURRENT_DATE,1," + row["clientid"] + ");";

                    var cmd2 = new NpgsqlCommand(sql2, cn);
                    cmd2.CommandTimeout = 30;
                    cmd2.ExecuteNonQuery();
                    RecordEntry($"Added sanctions alarm to {name}.");
                }
            }
            catch (Exception e)
            {
                RecordEntry(e.Message);
            }
        }

        private void CheckIsLast()
        {
            try
            {
                int x1 = 0;
                while (x1 < 150000)
                {
                    RecordEntry($"Starting ISLAST query...{x1}");
                    string sqlupdate = $"UPDATE offer2 SET islast=offer_islast(offerid) WHERE offerid > " +
                                       $"{x1} and offerid<={x1 + RowCountStep};";
                    NpgsqlCommand prj = new NpgsqlCommand(sqlupdate, cn);
                    prj.CommandTimeout = 3600; // 1 час
                    var n = prj.ExecuteNonQuery();
                    if (n != 0) RecordEntry($"ISLAST query complete {x1} records affected {n}");
                    x1 += RowCountStep;
                }
            }
            catch (Exception e)
            {
                RecordEntry(e.Message);
            }
        }

        private void CheckProjectsActive()
        {
            DateTime now = DateTime.Now.Date;

            string sql = "SELECT projectid, prj_statusid, probable_date FROM projects " +
                " WHERE prj_statusid=" + (int)ProjectStatus.Active + ";";

            var cmd = new NpgsqlCommand(sql, cn);
            var da = new NpgsqlDataAdapter();
            var dt = new DataTable();
            da.SelectCommand = cmd;
            da.Fill(dt);
            RecordEntry($"CheckProjectsActive - filled rows {dt.Rows.Count}.");

            foreach (DataRow project in dt.Rows)
            {
                DateTime probableDate = Convert.ToDateTime(project["probable_date"]);
                probableDate.AddMonths(1);

                sql = "SELECT Max(fix) AS MaxOffix FROM offer2 WHERE projectid=" + project["projectid"] + ";";
                var cmd2 = new NpgsqlCommand(sql, cn);
                var da2 = new NpgsqlDataAdapter();
                var dt2 = new DataTable();
                da2.SelectCommand = cmd2;
                da2.Fill(dt2);
                foreach (DataRow offer in dt2.Rows)
                {
                    if (offer["MaxOffix"].GetType() != typeof(DBNull))
                    {
                        if ((short?)offer["MaxOffix"] > 7)
                        {
                            RecordEntry(project["projectid"] + " old status " +
                                project["prj_statusid"] + " new status Closed");
                            SetProjectStatus(project["projectid"], ProjectStatus.Closed);
                        }
                        else if ((short?)offer["MaxOffix"] > 3)
                        {
                            RecordEntry(project["projectid"] + " old status " +
                                project["prj_statusid"] + " new status Order");
                            SetProjectStatus(project["projectid"], ProjectStatus.Order);
                        }
                        else if (probableDate < now)
                        {
                            RecordEntry(project["projectid"] + " old status " +
                                project["prj_statusid"] + " new status Frozen");
                            SetProjectStatus(project["projectid"], ProjectStatus.Frozen);
                        }
                    }
                }
            }
        }

        private void CheckProjectsWarranty()
        {
            string sql = "SELECT p.projectid,p.prj_statusid,s.warr_end,s.warr_add " +
                    " FROM serv AS s LEFT JOIN projects AS p ON s.projectid = p.projectid " +
                    " WHERE s.warr_end IS NOT NULL AND s.projectid > 0 ;";

            var cmd = new NpgsqlCommand(sql, cn);

            var da = new NpgsqlDataAdapter();
            var dt = new DataTable();

            da.SelectCommand = cmd;
            da.Fill(dt);
            RecordEntry($"CheckProjectsWarranty - filled rows {dt.Rows.Count}.");
            DateTime now = DateTime.Now.Date;

            foreach (DataRow serv in dt.Rows)
            {
                int? days = serv["warr_add"] as int?;

                DateTime warrDate = Convert.ToDateTime(serv["warr_end"]);

                if (warrDate > now)
                {
                    if ((int)ProjectStatus.Warranty != (int)serv["prj_statusid"])
                    {
                        RecordEntry(serv["projectid"] + " old status " +
                            serv["prj_statusid"] + " new status Warranty");
                        SetProjectStatus(serv["projectid"], ProjectStatus.Warranty);
                    }
                }
                else if ((int)ProjectStatus.Active != (int)serv["prj_statusid"])
                {
                    if ((int)ProjectStatus.Closed != (int)serv["prj_statusid"])
                    {
                        RecordEntry(serv["projectid"] + " old status " +
                            serv["prj_statusid"] + " new status Closed");
                        SetProjectStatus(serv["projectid"], ProjectStatus.Closed);
                    }
                }
            }
        }

        private void SetProjectStatus(object projectid, ProjectStatus status)
        {
            string sqlupdate = "UPDATE projects SET prj_statusid=" + (int)status + " WHERE projectid=" + projectid + ";";
            NpgsqlCommand prj = new NpgsqlCommand(sqlupdate, cn);
            var n = prj.ExecuteNonQuery();

            if (status == ProjectStatus.Active) return;

            sqlupdate = "UPDATE alarms SET complete = true " +
                        "WHERE (tableid=3 OR tableid=43 OR tableid=45) AND rowid=" + projectid + ";";
            prj = new NpgsqlCommand(sqlupdate, cn);
            n = prj.ExecuteNonQuery();
        }

        private void RecordEntry(string argument)
        {
            lock (obj)
            {
                using (StreamWriter writer = new StreamWriter("D:\\PostgreSQL\\templog.txt", true))
                {
                    writer.WriteLine($"{DateTime.Now:dd/MM/yyyy hh:mm:ss} - {argument}");
                    writer.Flush();
                }
            }
        }

        public void Dispose()
        {
            cn.Close();
        }
    }
}

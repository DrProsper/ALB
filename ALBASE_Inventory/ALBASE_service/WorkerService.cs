using System;
using System.IO;
using System.ServiceProcess;
using System.Threading;

namespace ALBASE_service
{
    public partial class WorkerService : ServiceBase
    {
        Logger logger;

        public WorkerService()
        {
            InitializeComponent();
            this.CanStop = true;
            this.CanPauseAndContinue = true;
            this.AutoLog = true;
        }

        protected override void OnStart(string[] args)
        {
            logger = new Logger();

            Thread loggerThread = new Thread(logger.Start);
            loggerThread.Start();


            try
            {
                if (args.Length == 0)
                {
                    logger.RecordEntry("Please enter a numeric argument = number of seconds.");
                }
                else
                {
                    bool test = int.TryParse(args[0], out logger.Timeout);
                    if (!test)
                    {
                        logger.RecordEntry("Please enter a numeric argument = number of seconds.");
                    }
                    else
                    {
                    }
                }

            }
            catch
            {
                logger.RecordEntry("Error!");
            }
        }

        protected override void OnStop()
        {
            logger.Stop();
            Thread.Sleep(2000);
        }
    }

    class Logger
    {
        object obj = new object();
        bool enabled = true;
        public int Timeout = 43200; // 12 часов

        //public Logger()
        //{
        //}

        public void Start()
        {
            while (enabled)
            {

                RecordEntry("*** Start task");
                using (Model.Connection cn = new Model.Connection())
                {
                    cn.CheckProjects();
                }
                RecordEntry("*** End task");
                //RecordEntry(Cn.List.Count.ToString());                
                Thread.Sleep(Timeout * 1000);
            }
        }
        public void Stop()
        {
            enabled = false;
        }

        public void RecordEntry(string argument)
        {
            lock (obj)
            {
                using (StreamWriter writer = new StreamWriter(@"D:\PostgreSQL\templog.txt", true))
                {
                    writer.WriteLine($"{DateTime.Now:dd/MM/yyyy H:mm:ss} - {argument}");
                    //writer.WriteLine(String.Format("{0} Количество пользователей в базе {1}",
                    writer.Flush();
                }
            }
        }
    }
}

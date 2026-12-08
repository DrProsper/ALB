using Microsoft.EntityFrameworkCore.Infrastructure;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.Update;

namespace ALB.CommonLibrary.Extensions;

public static partial class DbContextExtensions
{
    public static long GetNextSequenceValue(this DbContext context, string name, string? schema = null)
    {
        var sqlGenerator = context.GetService<IUpdateSqlGenerator>();
        var sql = sqlGenerator.GenerateNextSequenceValueOperation(name, schema ?? context.Model.GetDefaultSchema());
        var rawCommandBuilder = context.GetService<IRawSqlCommandBuilder>();
        var command = rawCommandBuilder.Build(sql);
        var connection = context.GetService<IRelationalConnection>();
        var logger = context.GetService<IRelationalCommandDiagnosticsLogger>();
        var parameters = new RelationalCommandParameterObject(connection, null, null, context, logger);
        var result = command.ExecuteScalar(parameters);
        return Convert.ToInt64(result, CultureInfo.InvariantCulture);
    }

    public static void UndoChanges(this DbContext context)
    {
        foreach (var entry in context.ChangeTracker.Entries())
        {
            switch (entry.State)
            {
                case EntityState.Modified:
                    entry.State = EntityState.Unchanged;
                    break;
                case EntityState.Deleted:
                    entry.Reload();
                    break;
                case EntityState.Added:
                    entry.State = EntityState.Detached;
                    break;
                case EntityState.Detached:
                    break;
                case EntityState.Unchanged:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }

    public static Task UndoChangesAsync<T>(this DbContext context, T entity) where T : class
    {
        UndoChanges<T>(context, entity);
        return Task.CompletedTask;
    }

    public static void UndoChanges<T>(this DbContext context, T entity) where T : class
    {
        var entry = (from x in context.ChangeTracker.Entries<T>()
                     where x.Entity.Equals(entity)
                     select x).FirstOrDefault();
        if (entry is null) return;

        switch (entry.State)
        {
            case EntityState.Modified:
                entry.State = EntityState.Unchanged;
                break;
            case EntityState.Deleted:
                entry.Reload();
                break;
            case EntityState.Added:
                entry.State = EntityState.Detached;
                break;
            case EntityState.Detached:
                break;
            case EntityState.Unchanged:
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    public static void UndoChanges<T>(this DbContext context) where T : class
    {
        foreach (var entry in context.ChangeTracker.Entries<T>())
        {
            switch (entry.State)
            {
                case EntityState.Modified:
                    entry.State = EntityState.Unchanged;
                    break;
                case EntityState.Deleted:
                    entry.Reload();
                    break;
                case EntityState.Added:
                    entry.State = EntityState.Detached;
                    break;
                case EntityState.Detached:
                    break;
                case EntityState.Unchanged:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }

    public static bool IsDirty<T>(this DbContext context, T entity) where T : class
    {
        var entry = (from x in context.ChangeTracker.Entries<T>()
                     where x.Entity.Equals(entity)
                     select x).FirstOrDefault();
        if (entry is null) return false;

        return entry.State switch
        {
            EntityState.Modified => true,
            EntityState.Deleted => true,
            EntityState.Added => true,
            _ => false
        };
    }

    public static bool IsDirty(this DbContext context)
    {
        bool result = false;

        foreach (var entry in context.ChangeTracker.Entries())
        {
            result = entry.State switch
            {
                EntityState.Modified => true,
                EntityState.Deleted => true,
                EntityState.Added => true,
                _ => false
            };
            if (result) break;
        }

        return result;
    }
}

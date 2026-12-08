using System.Reflection;
using ALB.CommonLibrary.Attributes;

namespace ALB.DataModel.Data;

public static class ModelBuilderExtensions
{
    public static void AddConcurencyTokens(this ModelBuilder modelBuilder)
    {
        var entityTypes = modelBuilder.Model.GetEntityTypes()
            .Where(e => typeof(IHasConcurrencyToken).IsAssignableFrom(e.ClrType));
        foreach (var entityType in entityTypes)
        {
            modelBuilder.Entity(entityType.ClrType)
                .Property("Xmin")
                .IsRowVersion();
        }
    }

    public static void SetDefaultValuesTableName(this ModelBuilder modelBuilder)
    {
        foreach (var entity in modelBuilder.Model.GetEntityTypes().Where(x => x.ClrType.GetCustomAttribute(typeof(TableAttribute)) != null))
        {
            var entityClass = entity.ClrType;
            var tAttr = entityClass.GetCustomAttribute(typeof(TableAttribute)) as TableAttribute;

            modelBuilder.Entity(entityClass).ToTable(tAttr!.Name);

            // Set column type to character varying(x) to MaxStringLenghAttribute(x)
            foreach (var property in entityClass.GetProperties()
                         .Where(p => p.PropertyType == typeof(string) &&
                                     p.CustomAttributes.Any(a => a.AttributeType == typeof(MaxStringLenghAttribute))))
            {
                var pAttr = property.GetCustomAttribute(typeof(MaxStringLenghAttribute)) as MaxStringLenghAttribute;
                int? maxLengh = pAttr?.Length;
                if (maxLengh is not null)
                {
                    modelBuilder.Entity(entityClass)
                        .Property(property.Name)
                        .HasColumnType($"character varying({maxLengh})")
                        .HasMaxLength((int)maxLengh);
                }
            }

            // Set default valu to not nullable string, int and bool fields without DefaultValueAttribute
            foreach (var property in entityClass.GetProperties()
                         .Where(p => (p.PropertyType == typeof(string) ||
                                      //p.PropertyType == typeof(bool) ||
                                      p.PropertyType == typeof(int)
                                     ) && Nullable.GetUnderlyingType(p.PropertyType) == null &&
                                     p.CustomAttributes.All(c => c.AttributeType != typeof(DefaultValueAttribute))))
            {
                string defaultValueSql = "false";
                if (property.PropertyType == typeof(string))
                {
                    defaultValueSql = "''";
                }
                else if (property.PropertyType == typeof(int))
                {
                    defaultValueSql = "0";
                }

                modelBuilder.Entity(entityClass).Property(property.Name).HasDefaultValueSql(defaultValueSql);
            }

            // Set sefault values to Date Time and Guid fields
            foreach (var property in entityClass.GetProperties().Where(p => (
                         p.PropertyType == typeof(DateTime) || p.PropertyType == typeof(DateOnly) ||
                         p.PropertyType == typeof(TimeOnly) || p.PropertyType == typeof(Guid)
                         ) && p.CustomAttributes.Any(a => a.AttributeType == typeof(DatabaseGeneratedAttribute)
                              && p.CustomAttributes.All(c => c.AttributeType != typeof(DefaultValueAttribute)))))
            {
                string defaultValueSql;
                if (property.PropertyType == typeof(Guid))
                {
                    defaultValueSql = "gen_random_uuid()";
                }
                else if (property.PropertyType == typeof(DateOnly))
                {
                    defaultValueSql = "CURRENT_DATE";
                }
                else if (property.PropertyType == typeof(TimeOnly))
                {
                    defaultValueSql = "CURRENT_TIME";
                }
                else if (property.PropertyType == typeof(DateTime))
                {
                    defaultValueSql = "CURRENT_TIMESTAMP";
                }
                else
                {
                    throw new ArgumentOutOfRangeException();
                }
                ;

                modelBuilder.Entity(entityClass).Property(property.Name).HasDefaultValueSql(defaultValueSql);
            }

            // Fill default values
            foreach (var property in entityClass.GetProperties().Where(p => p.CustomAttributes.Any(a => a.AttributeType == typeof(DefaultValueAttribute))))
            {
                var pAttr = property.GetCustomAttribute(typeof(DefaultValueAttribute)) as DefaultValueAttribute;

                modelBuilder.Entity(entityClass).Property(property.Name).HasDefaultValueSql(pAttr?.Value?.ToString());
            }
        }
    }
}

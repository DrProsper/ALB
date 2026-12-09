using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using System.Reflection;

namespace ALB.CommonLibrary.Extensions;

public static class QueryableExtensions
{
    public static string? GetKeyField(Type type)
    {
        var allProperties = type.GetProperties();

        var keyProperty = allProperties.SingleOrDefault(p => p.IsDefined(typeof(KeyAttribute)));

        if (keyProperty is null) return null;
        return keyProperty.Name;
    }

    /// <summary>
    /// расширение <see cref="IQueryable{T}"/> формирует Linq запрос Where
    /// для искомой строки <paramref name="searchString"/> по полям <paramref name="fieldNames"/>
    /// поиск производится без учета регистра.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"><see cref="IQueryable{T}"/></param>
    /// <param name="fieldNames">список полей для поиска подстроки</param>
    /// <param name="searchString">искомая подстрока</param>
    /// <returns><see cref="IQueryable{T}"/></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public static IQueryable<T> WhereLikeAny<T>(
        this IQueryable<T> source,
        string?[]? fieldNames,
        string? searchString)
    {
        if (string.IsNullOrWhiteSpace(searchString)) return source;
        
        var parameter = Expression.Parameter(typeof(T), "x");
        Expression? combined = null;
        var pattern = $"%{searchString}%";

        if (fieldNames != null)
        {
            var ilikeMethod = typeof(NpgsqlDbFunctionsExtensions).GetMethod(
                name: nameof(NpgsqlDbFunctionsExtensions.ILike),
                types: [typeof(DbFunctions), typeof(string), typeof(string)]
            );

            if (ilikeMethod == null)
                throw new InvalidOperationException("ILike method not found in NpgsqlDbFunctionsExtensions");

            foreach (var fieldName in fieldNames)
            {
                if (fieldName == null) continue;
                var property = Expression.Property(parameter, fieldName);
                var notNull = Expression.NotEqual(property, Expression.Constant(null));

                var dbFunctions = Expression.Constant(EF.Functions);
                var ilikeCall = Expression.Call(
                    ilikeMethod,
                    dbFunctions,
                    property,
                    Expression.Constant(pattern)
                );

                var fieldCondition = Expression.AndAlso(notNull, ilikeCall);

                combined = combined == null ? fieldCondition : Expression.OrElse(combined, fieldCondition);
            }
        }

        if (combined == null) return source;

        var lambda = Expression.Lambda<Func<T, bool>>(combined, parameter);
        return source.Where(lambda);
    }

    public static IQueryable<T> Search<T>(this IQueryable<T> source,
        string? searchString,
        string fieldName)
    {
        if (searchString is null) return source;
        var parameter = Expression.Parameter(typeof(T), "x");
        var property = Expression.Property(parameter, fieldName);

        // Проверка на null
        var notNull = Expression.NotEqual(property, Expression.Constant(null));

        // Вызов EF.Functions.ILike через NpgsqlDbFunctionsExtensions
        var ilikeMethod = typeof(NpgsqlDbFunctionsExtensions).GetMethod(
            name: nameof(NpgsqlDbFunctionsExtensions.ILike),
            types: [typeof(DbFunctions), typeof(string), typeof(string)]
        );

        if (ilikeMethod == null)
            throw new InvalidOperationException("ILike method not found in NpgsqlDbFunctionsExtensions");

        var dbFunctions = Expression.Constant(EF.Functions);
        var ilikeCall = Expression.Call(
            ilikeMethod,
            dbFunctions,
            property,
            Expression.Constant($"%{searchString}%")
        );

        // Объединяем условия
        var combined = Expression.AndAlso(notNull, ilikeCall);
        var lambda = Expression.Lambda<Func<T, bool>>(combined, parameter);

        return source.Where(lambda);
    }

    public static IQueryable<T> Order<T>(this IQueryable<T> source, string? orderBy,
        SortDirect sortBy = SortDirect.Ascending)
    {
        if (orderBy is not null)
        {
            source = sortBy switch
            {
                SortDirect.Ascending => source.OrderBy(r => EF.Property<object>(r, orderBy)),
                SortDirect.Descending => source.OrderByDescending(r => EF.Property<object>(r, orderBy)),
                _ => source
            };
        }
        return source;
        // Obsolette: Этот вызов мне показался дольше и сложнее
        /*return source.GetOrderByQuery(orderBy,
         sortBy == SortDirect.Descending ? "OrderByDescending" : "OrderBy");*/
    }

    public static IQueryable<T> OrderBy<T>(this IQueryable<T> source, string orderBy)
    {
        return source.GetOrderByQuery(orderBy, "OrderBy");
    }

    public static IQueryable<T> OrderByDescending<T>(this IQueryable<T> source, string orderBy)
    {
        return source.GetOrderByQuery(orderBy, "OrderByDescending");
    }

    private static IQueryable<T> GetOrderByQuery<T>(this IQueryable<T> source, string orderBy, string methodName)
    {
        var sourceType = typeof(T);
        var property = sourceType.GetProperty(orderBy);
        var parameterExpression = Expression.Parameter(sourceType, "x");
        var getPropertyExpression = Expression.MakeMemberAccess(parameterExpression, property!);
        var orderByExpression = Expression.Lambda(getPropertyExpression, parameterExpression);
        var resultExpression = Expression.Call(typeof(Queryable), methodName,
            new[] { sourceType, property!.PropertyType }, source.Expression,
            orderByExpression);

        return source.Provider.CreateQuery<T>(resultExpression);
    }

    /// <summary>
    /// Возвращает <see cref="IQueryable{T}" /> как часть строк из выборки по <paramref name="source"/><br/>
    /// Используется <see cref="PagerOptions.Page"/> и <see cref="PagerOptions.PageSize"/> в случае,
    /// если <see cref="ListOptions.IsVirtual"/> не установлен, иначе используется
    /// <see cref="PagerOptions.StartIndex"/> и <see cref="PagerOptions.RowsCount"/><br/>
    /// 
    /// Также интегрирована сортировка по параметрам <see cref="ListOptions.SortColumn"/>
    /// и <see cref="ListOptions.SortDirection"/>.
    /// </summary>
    /// <typeparam name="T">Тип элементов из <paramref name="source" />.</typeparam>
    /// <param name="source">Смотри <see cref="IQueryable{T}" /> для создания списка.</param>
    /// <param name="options"></param>
    /// <returns></returns>
    public static IQueryable<T> GetPage<T>(this IQueryable<T> source, ListOptions options)
        => GetPageRows(source.Order(options.SortColumn, options.SortDirection), options.Pager);

    /// <summary>Применяет сортировку списка и использует уникальный ключ при равенстве значений.</summary>
    public static IQueryable<T> GetPage<T, TKey>(this IOrderedQueryable<T> source, ListOptions options,
        Expression<Func<T, TKey>> uniqueKey)
    {
        // Order либо оставляет исходный порядок, либо создаёт новый через OrderBy.
        var sorted = (IOrderedQueryable<T>)source.Order(options.SortColumn, options.SortDirection);
        return GetPageRows(sorted.ThenBy(uniqueKey), options.Pager);
    }

    /// <summary>Выбирает диапазон с порядком, уже заданным вызывающим запросом.</summary>
    public static IQueryable<T> GetPage<T>(this IOrderedQueryable<T> source, PagerOptions pager) =>
        GetPageRows(source, pager);

    private static IQueryable<T> GetPageRows<T>(IQueryable<T> source, PagerOptions pager) =>
        pager.IsVirtual
            ? source.Skip(pager.StartIndex).Take(pager.RowsCount)
            : source.Skip(pager.Page * pager.PageSize).Take(pager.PageSize);
}

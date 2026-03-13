using IMAS_API_Example.Shared.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Reflection;

namespace IMAS_API_Example.Shared.Extensions
{
    public static class QueryableExtensions
    {
        public static IQueryable<T> ApplySearch<T>(this IQueryable<T> query, string? searchTerm, params string[] searchProperties)
        {
            if (string.IsNullOrWhiteSpace(searchTerm) || !searchProperties.Any())
                return query;

            var parameter = Expression.Parameter(typeof(T), "x");
            Expression? combinedExpression = null;

            foreach (var property in searchProperties)
            {
                try
                {
                    // Handle nested properties (e.g., "Stok.Nama")
                    Expression propertyAccess = parameter;
                    var propertyParts = property.Split('.');

                    foreach (var part in propertyParts)
                    {
                        propertyAccess = Expression.Property(propertyAccess, part);
                    }

                    // Skip if the final property is not a string
                    if (propertyAccess.Type != typeof(string))
                        continue;

                    var toLowerMethod = typeof(string).GetMethod("ToLower", Type.EmptyTypes);
                    var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) });

                    if (toLowerMethod != null && containsMethod != null)
                    {
                        // Add null check for navigation properties
                        Expression nullCheck = parameter;
                        Expression? nullCheckExpression = null;

                        for (int i = 0; i < propertyParts.Length - 1; i++)
                        {
                            nullCheck = Expression.Property(nullCheck, propertyParts[i]);
                            var notNullCheck = Expression.NotEqual(nullCheck, Expression.Constant(null, nullCheck.Type));
                            nullCheckExpression = nullCheckExpression == null
                                ? notNullCheck
                                : Expression.AndAlso(nullCheckExpression, notNullCheck);
                        }

                        // Also check the string property itself is not null
                        var stringNotNull = Expression.NotEqual(propertyAccess, Expression.Constant(null, typeof(string)));
                        nullCheckExpression = nullCheckExpression == null
                            ? stringNotNull
                            : Expression.AndAlso(nullCheckExpression, stringNotNull);

                        var propertyToLower = Expression.Call(propertyAccess, toLowerMethod);
                        var searchTermLower = Expression.Constant(searchTerm.ToLower());
                        var containsExpression = Expression.Call(propertyToLower, containsMethod, searchTermLower);

                        // Combine null check with contains expression
                        var safeContainsExpression = Expression.AndAlso(nullCheckExpression, containsExpression);

                        combinedExpression = combinedExpression == null
                            ? safeContainsExpression
                            : Expression.OrElse(combinedExpression, safeContainsExpression);
                    }
                }
                catch (ArgumentException)
                {
                    // Property doesn't exist, skip it
                    continue;
                }
            }

            if (combinedExpression != null)
            {
                var lambda = Expression.Lambda<Func<T, bool>>(combinedExpression, parameter);
                query = query.Where(lambda);
            }

            return query;
        }

        public static IQueryable<T> ApplySort<T>(this IQueryable<T> query, string? sortBy, bool sortDescending)
        {
            if (string.IsNullOrWhiteSpace(sortBy))
                return query;

            var parameter = Expression.Parameter(typeof(T), "x");
            var property = Expression.Property(parameter, sortBy);
            var lambda = Expression.Lambda(property, parameter);

            var methodName = sortDescending ? "OrderByDescending" : "OrderBy";
            var resultExpression = Expression.Call(
                typeof(Queryable),
                methodName,
                new Type[] { typeof(T), property.Type },
                query.Expression,
                Expression.Quote(lambda)
            );

            return query.Provider.CreateQuery<T>(resultExpression);
        }

        public static async Task<DataGridResponse<T>> ToDataGridResponseAsync<T>(
            this IQueryable<T> query,
            DataGridRequest request)
        {
            var totalRecords = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalRecords / request.PageSize);

            var data = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            return new DataGridResponse<T>
            {
                Data = data,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                CurrentPage = request.Page,
                PageSize = request.PageSize,
                HasNextPage = request.Page < totalPages,
                HasPreviousPage = request.Page > 1
            };
        }
    }
}
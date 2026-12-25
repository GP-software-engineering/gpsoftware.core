using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using GPSoftware.Core.Validation;


namespace GPSoftware.Core.Linq {

    /// <summary>
    ///     Some useful extension methods for <see cref="IQueryable{T}"/>.
    /// </summary>
    public static class QueryableExtensions {

        /// <summary>
        ///     Applies a flat search filter over every property marked with <see cref="FlatSearchAllowedAttribute"/>.
        ///     Uses Expression Trees to ensure compatibility with EF Core translation to SQL.
        /// </summary>
        /// <typeparam name="T">Entity (or DTO) type being queried.</typeparam>
        /// <param name="query">Queryable to filter.</param>
        /// <param name="searchTerm">Text typed by the user. A null/blank term leaves the query untouched.</param>
        /// <returns>The filtered queryable, or an empty one when the term cannot match any property.</returns>
        /// <remarks>
        ///     <para>
        ///         The matching rule depends on the type of the marked property; the candidates are combined
        ///         with <c>OR</c>, so a row is returned as soon as one property matches.
        ///     </para>
        ///     <list type="bullet">
        ///         <item>
        ///             <description>
        ///                 <b>string</b> — case-insensitive <c>Contains</c>:
        ///                 <c>e.Prop != null &amp;&amp; e.Prop.ToLower().Contains(term)</c>.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <description>
        ///                 <b>numeric types</b> (<see cref="byte"/>, <see cref="sbyte"/>, <see cref="short"/>,
        ///                 <see cref="ushort"/>, <see cref="int"/>, <see cref="uint"/>, <see cref="long"/>,
        ///                 <see cref="ulong"/>, <see cref="float"/>, <see cref="double"/>, <see cref="decimal"/>
        ///                 and their <see cref="Nullable{T}"/> forms) — <b>exact equality</b> with the term parsed
        ///                 as that type. The term is parsed with the current culture and then with the invariant
        ///                 one, so both <c>1250.50</c> and <c>1250,50</c> find <c>1250.50m</c>. Partial matches are
        ///                 intentionally not supported: a "contains" over a number needs <c>ToString()</c>, which
        ///                 EF Core cannot translate on every provider.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <description>
        ///                 <b>any other type</b> (dates, booleans, enums, …) — ignored. The attribute is not an
        ///                 error: the property simply does not take part in the search, so a misapplied attribute
        ///                 can never break the query.
        ///             </description>
        ///         </item>
        ///     </list>
        ///     <para>
        ///         If the type declares searchable properties but the term cannot be applied to any of them
        ///         (for example <c>"abc"</c> against numeric columns only) the method returns an <b>empty</b>
        ///         result rather than the unfiltered query, so a non matching term never shows every row.
        ///     </para>
        /// </remarks>
        public static IQueryable<T> ApplyFlatSearch<T>(this IQueryable<T> query, string searchTerm) {
            Check.NotNull(query, nameof(query));
            if (string.IsNullOrWhiteSpace(searchTerm)) return query;

            // The string comparison is case-insensitive, so the term is lowered only once.
            var loweredTerm = searchTerm.ToLower();

            var searchableProperties = typeof(T).GetProperties()
                .Where(property => Attribute.IsDefined(property, typeof(FlatSearchAllowedAttribute)))
                .Where(property => IsFlatSearchableType(property.PropertyType))
                .ToList();

            // Nothing to search on: leave the query untouched (backward-compatible behaviour).
            if (searchableProperties.Count == 0) return query;

            var parameter = Expression.Parameter(typeof(T), "e");

            Expression? combinedExpression = null;
            foreach (var property in searchableProperties) {
                foreach (var predicate in BuildPredicates(parameter, property, loweredTerm)) {
                    combinedExpression = combinedExpression == null
                        ? predicate
                        : Expression.OrElse(combinedExpression, predicate);
                }
            }

            // The term matches none of the searchable properties: an empty result is the correct answer,
            // because returning the unfiltered query would silently show every row.
            combinedExpression ??= Expression.Constant(false);

            return query.Where(Expression.Lambda<Func<T, bool>>(combinedExpression, parameter));
        }

        private static readonly MethodInfo s_stringToLowerMethod =
            typeof(string).GetMethod(nameof(string.ToLower), Type.EmptyTypes)!;

        private static readonly MethodInfo s_stringContainsMethod =
            typeof(string).GetMethod(nameof(string.Contains), new[] { typeof(string) })!;

        /// <summary>
        ///     Maps every numeric <see cref="Type"/> supported by the flat search to its culture-aware parser.
        ///     <c>TryParse</c> is used so that a non numeric term produces an ordinary "no match" instead of
        ///     an exception.
        /// </summary>
        private static readonly Dictionary<Type, Func<string, IFormatProvider, object?>> s_numberParsers =
            new Dictionary<Type, Func<string, IFormatProvider, object?>> {
                [typeof(byte)]    = (text, culture) => byte.TryParse(text, NumberStyles.Integer, culture, out var byteValue) ? byteValue : (object?)null,
                [typeof(sbyte)]   = (text, culture) => sbyte.TryParse(text, NumberStyles.Integer, culture, out var sbyteValue) ? sbyteValue : (object?)null,
                [typeof(short)]   = (text, culture) => short.TryParse(text, NumberStyles.Integer, culture, out var shortValue) ? shortValue : (object?)null,
                [typeof(ushort)]  = (text, culture) => ushort.TryParse(text, NumberStyles.Integer, culture, out var ushortValue) ? ushortValue : (object?)null,
                [typeof(int)]     = (text, culture) => int.TryParse(text, NumberStyles.Integer, culture, out var intValue) ? intValue : (object?)null,
                [typeof(uint)]    = (text, culture) => uint.TryParse(text, NumberStyles.Integer, culture, out var uintValue) ? uintValue : (object?)null,
                [typeof(long)]    = (text, culture) => long.TryParse(text, NumberStyles.Integer, culture, out var longValue) ? longValue : (object?)null,
                [typeof(ulong)]   = (text, culture) => ulong.TryParse(text, NumberStyles.Integer, culture, out var ulongValue) ? ulongValue : (object?)null,
                [typeof(float)]   = (text, culture) => float.TryParse(text, NumberStyles.Float | NumberStyles.AllowThousands, culture, out var floatValue) ? floatValue : (object?)null,
                [typeof(double)]  = (text, culture) => double.TryParse(text, NumberStyles.Float | NumberStyles.AllowThousands, culture, out var doubleValue) ? doubleValue : (object?)null,
                [typeof(decimal)] = (text, culture) => decimal.TryParse(text, NumberStyles.Number, culture, out var decimalValue) ? decimalValue : (object?)null,
            };

        /// <summary>Returns true when the flat search knows how to match the given property type.</summary>
        /// <param name="propertyType">Declared type of the property, possibly <see cref="Nullable{T}"/>.</param>
        private static bool IsFlatSearchableType(Type propertyType) {
            var underlyingType = Nullable.GetUnderlyingType(propertyType) ?? propertyType;
            return underlyingType == typeof(string) || s_numberParsers.ContainsKey(underlyingType);
        }

        /// <summary>
        ///     Returns the cultures used to parse a numeric term: the current one first, then the invariant one.
        /// </summary>
        private static CultureInfo[] GetNumberCultures() {
            var currentCulture = CultureInfo.CurrentCulture;
            return Equals(currentCulture, CultureInfo.InvariantCulture)
                ? new[] { CultureInfo.InvariantCulture }
                : new[] { currentCulture, CultureInfo.InvariantCulture };
        }

        /// <summary>
        ///     Builds the predicates contributed by a single property for the given term. Returns no predicate
        ///     when the term cannot be applied to that property (for example <c>"abc"</c> for an <see cref="int"/>).
        /// </summary>
        /// <param name="parameter">Parameter of the lambda being built.</param>
        /// <param name="property">Marked property to match against.</param>
        /// <param name="loweredTerm">Search term already lowered for the string comparison.</param>
        private static IEnumerable<Expression> BuildPredicates(ParameterExpression parameter, PropertyInfo property, string loweredTerm) {
            var propertyAccess = Expression.Property(parameter, property);
            var underlyingType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;

            if (underlyingType == typeof(string)) {
                // e.Prop != null && e.Prop.ToLower().Contains(term)
                var nullCheck = Expression.NotEqual(propertyAccess, Expression.Constant(null, typeof(string)));
                var loweredProperty = Expression.Call(propertyAccess, s_stringToLowerMethod);
                var contains = Expression.Call(loweredProperty, s_stringContainsMethod, Expression.Constant(loweredTerm, typeof(string)));
                yield return Expression.AndAlso(nullCheck, contains);
                yield break;
            }

            if (!s_numberParsers.TryGetValue(underlyingType, out var parser)) yield break;

            // The same term can be valid in more than one culture ("1250.50" vs "1250,50"), and the separators
            // are ambiguous: every successful parsing becomes an equality candidate, so the row is found
            // whichever culture the user typed the number in.
            var candidates = new List<object>(2);
            foreach (var culture in GetNumberCultures()) {
                var parsedValue = parser(loweredTerm, culture);
                if (parsedValue == null || candidates.Contains(parsedValue)) continue;
                candidates.Add(parsedValue);
            }

            foreach (var candidate in candidates) {
                Expression constant = Expression.Constant(candidate, underlyingType);
                if (underlyingType != property.PropertyType) {
                    // int -> int? so that nullable columns are compared too (SQL: Prop = @p).
                    constant = Expression.Convert(constant, property.PropertyType);
                }

                yield return Expression.Equal(propertyAccess, constant);
            }
        }

        /// <summary>
        /// Used for paging. Can be used as an alternative to Skip(...).Take(...) chaining.
        /// </summary>
        public static IQueryable<T> PageBy<T>(this IQueryable<T> query, int skipCount, int maxResultCount) {
            Check.NotNull(query, nameof(query));

            return query.Skip(skipCount).Take(maxResultCount);
        }

        /// <summary>
        /// Used for paging. Can be used as an alternative to Skip(...).Take(...) chaining.
        /// </summary>
        public static TQueryable PageBy<T, TQueryable>(this TQueryable query, int skipCount, int maxResultCount)
            where TQueryable : IQueryable<T> {
            Check.NotNull(query, nameof(query));

            return (TQueryable)query.Skip(skipCount).Take(maxResultCount);
        }

        /// <summary>
        /// Filters a <see cref="IQueryable{T}"/> by given predicate if given condition is true.
        /// </summary>
        /// <param name="query">Queryable to apply filtering</param>
        /// <param name="condition">A boolean value</param>
        /// <param name="predicate">Predicate to filter the query</param>
        /// <returns>Filtered or not filtered query based on <paramref name="condition"/></returns>
        public static IQueryable<T> WhereIf<T>(this IQueryable<T> query, bool condition, Expression<Func<T, bool>> predicate) {
            Check.NotNull(query, nameof(query));

            return condition
                ? query.Where(predicate)
                : query;
        }

        /// <summary>
        /// Filters a <see cref="IQueryable{T}"/> by given predicate if given condition is true.
        /// </summary>
        /// <param name="query">Queryable to apply filtering</param>
        /// <param name="condition">A boolean value</param>
        /// <param name="predicate">Predicate to filter the query</param>
        /// <returns>Filtered or not filtered query based on <paramref name="condition"/></returns>
        public static TQueryable WhereIf<T, TQueryable>(this TQueryable query, bool condition, Expression<Func<T, bool>> predicate)
            where TQueryable : IQueryable<T> {
            Check.NotNull(query, nameof(query));

            return condition
                ? (TQueryable)query.Where(predicate)
                : query;
        }

        /// <summary>
        /// Filters a <see cref="IQueryable{T}"/> by given predicate if given condition is true.
        /// </summary>
        /// <param name="query">Queryable to apply filtering</param>
        /// <param name="condition">A boolean value</param>
        /// <param name="predicate">Predicate to filter the query</param>
        /// <returns>Filtered or not filtered query based on <paramref name="condition"/></returns>
        public static IQueryable<T> WhereIf<T>(this IQueryable<T> query, bool condition, Expression<Func<T, int, bool>> predicate) {
            Check.NotNull(query, nameof(query));

            return condition
                ? query.Where(predicate)
                : query;
        }

        /// <summary>
        /// Filters a <see cref="IQueryable{T}"/> by given predicate if given condition is true.
        /// </summary>
        /// <param name="query">Queryable to apply filtering</param>
        /// <param name="condition">A boolean value</param>
        /// <param name="predicate">Predicate to filter the query</param>
        /// <returns>Filtered or not filtered query based on <paramref name="condition"/></returns>
        public static TQueryable WhereIf<T, TQueryable>(this TQueryable query, bool condition, Expression<Func<T, int, bool>> predicate)
            where TQueryable : IQueryable<T> {
            Check.NotNull(query, nameof(query));

            return condition
                ? (TQueryable)query.Where(predicate)
                : query;
        }

        /// <summary>
        ///     Orders the query by the given property name (case-insensitive), building the expression tree dynamically
        ///     so that EF Core can still translate it to SQL.
        /// </summary>
        /// <typeparam name="T">Entity type being queried.</typeparam>
        /// <param name="query">Queryable to order.</param>
        /// <param name="propertyName">Name of the property used for ordering.</param>
        /// <returns>The ordered queryable.</returns>
        public static IQueryable<T> OrderBy<T>(this IQueryable<T> query, string propertyName) {
            return OrderByInternal(query, propertyName, descending: false);
        }

        /// <summary>
        ///     Orders the query by the given property name (case-insensitive) in descending order, building the
        ///     expression tree dynamically so that EF Core can still translate it to SQL.
        /// </summary>
        /// <typeparam name="T">Entity type being queried.</typeparam>
        /// <param name="query">Queryable to order.</param>
        /// <param name="propertyName">Name of the property used for ordering.</param>
        /// <returns>The ordered queryable.</returns>
        public static IQueryable<T> OrderByDescending<T>(this IQueryable<T> query, string propertyName) {
            return OrderByInternal(query, propertyName, descending: true);
        }

        private static IQueryable<T> OrderByInternal<T>(IQueryable<T> query, string propertyName, bool descending) {
            Check.NotNull(query, nameof(query));
            Check.NotNullOrWhiteSpace(propertyName, nameof(propertyName));

            PropertyInfo? property = typeof(T).GetProperty(
                propertyName,
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (property is null) {
                throw new ArgumentException($"Property '{propertyName}' was not found on type '{typeof(T).Name}'.", nameof(propertyName));
            }

            ParameterExpression parameter = Expression.Parameter(typeof(T), "e");
            LambdaExpression keySelector = Expression.Lambda(Expression.Property(parameter, property), parameter);
            string methodName = descending ? nameof(Queryable.OrderByDescending) : nameof(Queryable.OrderBy);

            MethodCallExpression call = Expression.Call(
                typeof(Queryable),
                methodName,
                new[] { typeof(T), property.PropertyType },
                query.Expression,
                Expression.Quote(keySelector));

            return query.Provider.CreateQuery<T>(call);
        }

        /// <summary>
        ///     Sum of TimeSpan
        /// </summary>
        public static TimeSpan Sum<T>(this IEnumerable<T> source, Func<T, TimeSpan> selector) {
            return source.Select(selector).Aggregate(TimeSpan.Zero, (t1, t2) => t1 + t2);
        }
    }
}

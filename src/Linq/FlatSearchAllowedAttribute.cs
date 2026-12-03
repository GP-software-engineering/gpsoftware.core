using System;

namespace GPSoftware.Core.Linq {

    /// <summary>
    ///     Marks a property as searchable by the flat text search implemented by
    ///     <see cref="QueryableExtensions.ApplyFlatSearch{T}"/>.
    /// </summary>
    /// <remarks>
    ///     <para>The supported property types and their matching rule are:</para>
    ///     <list type="bullet">
    ///         <item>
    ///             <description>
    ///                 <b>string</b> — case-insensitive <c>Contains</c>, null-safe:
    ///                 searching <c>"rossi"</c> finds <c>"Mario Rossi"</c>.
    ///             </description>
    ///         </item>
    ///         <item>
    ///             <description>
    ///                 <b>numeric types</b> — <see cref="byte"/>, <see cref="sbyte"/>, <see cref="short"/>,
    ///                 <see cref="ushort"/>, <see cref="int"/>, <see cref="uint"/>, <see cref="long"/>,
    ///                 <see cref="ulong"/>, <see cref="float"/>, <see cref="double"/>, <see cref="decimal"/>
    ///                 and their <see cref="Nullable{T}"/> forms — <b>exact equality</b> with the term parsed
    ///                 as that type: searching <c>"42"</c> finds the row whose value is exactly <c>42</c>.
    ///                 The term is parsed with the current culture and with the invariant culture, so both
    ///                 <c>1250.50</c> and <c>1250,50</c> find <c>1250.50</c>.
    ///             </description>
    ///         </item>
    ///         <item>
    ///             <description>
    ///                 <b>any other type</b> (dates, booleans, enums, …) — silently ignored: the property simply
    ///                 does not take part in the search. Marking an unsupported type is not an error and cannot
    ///                 break the query.
    ///             </description>
    ///         </item>
    ///     </list>
    ///     <para>
    ///         Partial matching on numbers is deliberately not supported: a "contains" over a numeric column
    ///         requires a <c>ToString()</c> call, which EF Core cannot translate on every provider. Exact
    ///         equality is translated by every provider (SQL Server, PostgreSQL, SQLite, in-memory).
    ///     </para>
    /// </remarks>
    /// <example>
    ///     <code>
    ///     public class Member {
    ///         [FlatSearchAllowed] public string Name { get; set; }
    ///         [FlatSearchAllowed] public int RegistrationNumber { get; set; }
    ///         [FlatSearchAllowed] public decimal? Balance { get; set; }
    ///     }
    ///
    ///     // Name contains "42" OR RegistrationNumber == 42 OR Balance == 42
    ///     var page = members.ApplyFlatSearch("42");
    ///     </code>
    /// </example>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class FlatSearchAllowedAttribute : Attribute {
    }
}
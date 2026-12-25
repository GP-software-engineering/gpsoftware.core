using System;
using System.Collections.Generic;

namespace GPSoftware.Core.Extensions {

    /// <summary>
    ///     Generic extension methods for Collections />
    /// </summary>
    public static class CollectionExtension {

        /// <summary>
        ///     Checks whatever given array of object is null or has no item.
        /// </summary>
        public static bool IsNullOrEmpty<T>(this T[] source) {
            return source == null || source.Length <= 0;
        }

        /// <summary>
        ///     Checks whatever given array of object is null or has no item.
        /// </summary>
        public static bool IsNullOrEmpty<T>(this IReadOnlyCollection<T> source) {
            return source == null || source.Count <= 0;
        }

        /// <summary>
        ///     Checks whatever given array of object is null or has no item.
        /// </summary>
        public static bool IsNullOrEmpty<T>(this ICollection<T> source) {
            return source == null || source.Count <= 0;
        }

        /// <summary>
        ///     Checks whatever given array of object is null or has no item.
        /// </summary>
        public static bool IsNullOrEmpty<T>(this List<T> source) {
            return ((ICollection<T>)source).IsNullOrEmpty();
        }

        /// <summary>
        ///     Adds an item to the collection if it's not already in the collection.
        /// </summary>
        /// <param name="source">Collection</param>
        /// <param name="item">Item to check and add</param>
        /// <typeparam name="T">Type of the items in the collection</typeparam>
        /// <returns>Returns True if added, returns False if not.</returns>
        public static bool AddIfNotContains<T>(this ICollection<T> source, T item) {
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (source.Contains(item)) return false;
            source.Add(item);
            return true;
        }

        /// <summary>
        ///     Returns the element at the specified index of the sequence, or the default value of
        ///     <typeparamref name="T"/> (e.g. <c>null</c> for reference types) when the index is out of range
        ///     or negative. Never throws on out-of-range access.
        /// </summary>
        /// <typeparam name="T">Type of the items in the collection.</typeparam>
        /// <param name="source">The source sequence. A null sequence returns the default value.</param>
        /// <param name="index">The zero-based index of the element to retrieve.</param>
        /// <returns>The element at <paramref name="index"/>, or <c>default(T)</c> when not available.</returns>
        public static T? GetElementAtOrDefault<T>(this IEnumerable<T> source, int index) {
            if (source is null || index < 0) return default;

            if (source is IList<T> list) {
                return index < list.Count ? list[index] : default;
            }
            if (source is IReadOnlyList<T> readOnlyList) {
                return index < readOnlyList.Count ? readOnlyList[index] : default;
            }

            int currentIndex = 0;
            foreach (T item in source) {
                if (currentIndex == index) return item;
                currentIndex++;
            }
            return default;
        }
    }
}
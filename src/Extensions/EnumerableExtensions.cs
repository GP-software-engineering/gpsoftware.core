using System;
using System.Collections.Generic;
using System.Linq;

namespace GPSoftware.Core.Extensions {

    /// <summary>
    ///     Extension methods for <see cref="IEnumerable{T}"/>.
    /// </summary>
    public static class EnumerableExtensions {

        /// <summary>
        ///     Performs the specified action on each element of the sequence.
        /// </summary>
        public static void ForEach<T>(this IEnumerable<T> source, Action<T> action) {
            if (source is null) throw new ArgumentNullException(nameof(source));
            if (action is null) throw new ArgumentNullException(nameof(action));

            foreach (T item in source) {
                action(item);
            }
        }

        /// <summary>
        ///     Splits the sequence into consecutive batches of at most <paramref name="size"/> elements.
        ///     Available on every target framework (a polyfill for the .NET 6+ <c>Enumerable.Chunk</c>).
        /// </summary>
        public static IEnumerable<IReadOnlyList<T>> Batch<T>(this IEnumerable<T> source, int size) {
            if (source is null) throw new ArgumentNullException(nameof(source));
            if (size <= 0) throw new ArgumentOutOfRangeException(nameof(size), "Batch size must be greater than zero.");

            return BatchIterator(source, size);
        }

        private static IEnumerable<IReadOnlyList<T>> BatchIterator<T>(IEnumerable<T> source, int size) {
            var batch = new List<T>(size);
            foreach (T item in source) {
                batch.Add(item);
                if (batch.Count == size) {
                    yield return batch;
                    batch = new List<T>(size);
                }
            }
            if (batch.Count > 0) yield return batch;
        }

#if !NET6_0_OR_GREATER
        // Polyfills for .NET Standard 2.0, where these LINQ operators are not available.

        /// <summary>Returns distinct elements by comparing a key returned by <paramref name="keySelector"/>.</summary>
        public static IEnumerable<TSource> DistinctBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
            => DistinctBy(source, keySelector, null);

        /// <summary>Returns distinct elements by comparing a key returned by <paramref name="keySelector"/>.</summary>
        public static IEnumerable<TSource> DistinctBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IEqualityComparer<TKey>? comparer) {
            if (source is null) throw new ArgumentNullException(nameof(source));
            if (keySelector is null) throw new ArgumentNullException(nameof(keySelector));
            return DistinctByIterator(source, keySelector, comparer);
        }

        private static IEnumerable<TSource> DistinctByIterator<TSource, TKey>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IEqualityComparer<TKey>? comparer) {
            var seen = new HashSet<TKey>(comparer);
            foreach (TSource element in source) {
                if (seen.Add(keySelector(element))) yield return element;
            }
        }

        /// <summary>Returns the element with the minimal key according to <paramref name="selector"/>.</summary>
        public static TSource? MinBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> selector)
            => ExtremeBy(source, selector, Comparer<TKey>.Default, takeMin: true);

        /// <summary>Returns the element with the minimal key using the given comparer.</summary>
        public static TSource? MinBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> selector, IComparer<TKey>? comparer)
            => ExtremeBy(source, selector, comparer ?? Comparer<TKey>.Default, takeMin: true);

        /// <summary>Returns the element with the maximal key according to <paramref name="selector"/>.</summary>
        public static TSource? MaxBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> selector)
            => ExtremeBy(source, selector, Comparer<TKey>.Default, takeMin: false);

        /// <summary>Returns the element with the maximal key using the given comparer.</summary>
        public static TSource? MaxBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> selector, IComparer<TKey>? comparer)
            => ExtremeBy(source, selector, comparer ?? Comparer<TKey>.Default, takeMin: false);

        private static TSource? ExtremeBy<TSource, TKey>(IEnumerable<TSource> source, Func<TSource, TKey> selector, IComparer<TKey> comparer, bool takeMin) {
            if (source is null) throw new ArgumentNullException(nameof(source));
            if (selector is null) throw new ArgumentNullException(nameof(selector));

            using (IEnumerator<TSource> iterator = source.GetEnumerator()) {
                if (!iterator.MoveNext()) return default;

                TSource best = iterator.Current;
                TKey bestKey = selector(best);

                while (iterator.MoveNext()) {
                    TSource candidate = iterator.Current;
                    TKey candidateKey = selector(candidate);
                    int comparison = comparer.Compare(candidateKey, bestKey);
                    if (takeMin ? comparison < 0 : comparison > 0) {
                        best = candidate;
                        bestKey = candidateKey;
                    }
                }
                return best;
            }
        }

        /// <summary>Creates a <see cref="HashSet{T}"/> from the sequence.</summary>
        public static HashSet<TSource> ToHashSet<TSource>(this IEnumerable<TSource> source)
            => ToHashSet(source, null);

        /// <summary>Creates a <see cref="HashSet{T}"/> from the sequence using the given comparer.</summary>
        public static HashSet<TSource> ToHashSet<TSource>(this IEnumerable<TSource> source, IEqualityComparer<TSource>? comparer) {
            if (source is null) throw new ArgumentNullException(nameof(source));
            return new HashSet<TSource>(source, comparer);
        }
#endif
    }
}
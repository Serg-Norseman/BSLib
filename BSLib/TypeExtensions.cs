/*
 *  "BSLib".
 *  Copyright (C) 2009-2022 by Sergey V. Zhdanovskih.
 *
 *  This program is free software: you can redistribute it and/or modify
 *  it under the terms of the GNU General Public License as published by
 *  the Free Software Foundation, either version 3 of the License, or
 *  (at your option) any later version.
 *
 *  This program is distributed in the hope that it will be useful,
 *  but WITHOUT ANY WARRANTY; without even the implied warranty of
 *  MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 *  GNU General Public License for more details.
 *
 *  You should have received a copy of the GNU General Public License
 *  along with this program.  If not, see <http://www.gnu.org/licenses/>.
 */

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;

namespace BSLib
{
    /// <summary>
    /// Static methods to expand type operations.
    /// </summary>
    public static class TypeExtensions
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsNull<T>(this T obj) where T : class
        {
            return (obj == null);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsEmpty<T>(this T[] array)
        {
            return (array == null || array.Length == 0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsEmpty<T>(this IList<T> source)
        {
            return (source == null || source.Count == 0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsEmpty(this Array source)
        {
            return (source == null || source.Length == 0);
        }

        // a shared engine instead of a fresh time-seeded Random on
        // every call (on .NET Framework two calls in one tick produced
        // identical sequences); seeding goes through RandomHelper
        public static void Shuffle<T>(this T[] array)
        {
            int n = array.Length;
            while (n > 1) {
                int k = RandomHelper.GetRandom(n);
                n--;
                T temp = array[n];
                array[n] = array[k];
                array[k] = temp;
            }
        }

        public static void RemoveDuplicates<T>(this List<T> list, IComparer<T> comparer)
        {
            list.Sort(comparer);
            int numUnique = 0;
            for (int i = 0; i < list.Count; i++)
                if ((i == 0) || (comparer.Compare(list[numUnique - 1], list[i]) != 0))
                    list[numUnique++] = list[i];
            list.RemoveRange(numUnique, list.Count - numUnique);
        }

        /// <summary>
        ///   Clamp a value to a certain range.
        /// </summary>
        /// <typeparam name="T">The type of the value.</typeparam>
        /// <param name="val">The value to be clamped.</param>
        /// <param name="min">The lower bound.</param>
        /// <param name="max">The upper bound</param>
        /// <returns></returns>
        public static T Clamp<T>(this T val, T min, T max) where T : IComparable<T>
        {
            if (val.CompareTo(min) < 0) {
                return min;
            } else if (val.CompareTo(max) > 0) {
                return max;
            } else {
                return val;
            }
        }

        #region Inheritance

        public static bool IsDerivedFrom(this Type type, Type baseType)
        {
            return baseType.IsAssignableFrom(type);
        }

        public static bool IsImplementingInterface(this Type type, Type interfaceType)
        {
            return interfaceType.IsAssignableFrom(type);
        }

        public static bool IsDerivedFromOrImplements(this Type type, Type baseType)
        {
            return baseType.IsInterface ? type.IsImplementingInterface(baseType) : type.IsDerivedFrom(baseType);
        }

        #endregion

        #region Array operations

        public static void Clear<T>(this T[] array)
        {
            Array.Clear(array, 0, array.Length);
        }

        public static bool IsNullOrEmpty<T>(this T[] array)
        {
            return array.IsNull() || array.Length == 0;
        }

        public static void Rotate<T>(this IList<T> list, int distance)
        {
            int size = list.Count();
            if (size == 0)
                return;
            distance %= size;
            if (distance == 0)
                return;
            if (distance < 0)
                distance += size;

            // Determine the least common multiple of distance and size, as there
            // are (distance / LCM) loops to cycle through.
            int a = size;
            int lcm = distance;
            int b = a % lcm;
            while (b != 0) {
                a = lcm;
                lcm = b;
                b = a % lcm;
            }

            // Now, make the swaps. We must take the remainder every time through
            // the inner loop so that we don't overflow i to negative values.
            while (--lcm >= 0) {
                T o = list[lcm];
                for (int i = lcm + distance; i != lcm; i = (i + distance) % size) {
                    T prev = list[i];
                    list[i] = o;
                    o = prev;
                }
                list[lcm] = o;
            }
        }

        public static void AddRange<T>(this IList<T> list, IList<T> otherRange)
        {
            foreach (T item in otherRange)
                list.Add(item);
        }

        public static int IndexOf<T>(this T[] array, T item)
        {
            for (int i = 0; i < array.Length; i++) {
                if ((array[i] != null && array[i].Equals(item)) || (item == null && array[i] == null)) {
                    return i;
                }
            }
            return -1;
        }

        #endregion

        #region Char operations

        public static bool IsDigit(this char c)
        {
            return c >= '0' && c <= '9';
        }

        #endregion

        #region Dictionary operations

        public static void AddOrSet<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, TKey key, TValue value)
        {
            if (dictionary.ContainsKey(key)) {
                dictionary[key] = value;
            } else {
                dictionary.Add(key, value);
            }
        }

        public static TValue GetValueOrDefault<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key)
        {
            TValue value;
            return dictionary.TryGetValue(key, out value) ? value : default;
        }

        #endregion

        #region Stream operations

        private static readonly Encoding DefaultEncoding = Encoding.UTF8;

        public static Stream Streamify(this string theString, Encoding encoding = null)
        {
            return new MemoryStream((encoding ?? DefaultEncoding).GetBytes(theString));
        }

        public static string Stringify(this Stream theStream, Encoding encoding = null)
        {
            using (var reader = new StreamReader(theStream, encoding ?? DefaultEncoding)) {
                return reader.ReadToEnd();
            }
        }

        #endregion

        #region Enumerable

        /// <summary>
        ///   Wraps this object instance into an IEnumerable&lt;T&gt;
        ///   consisting of a single item.
        /// </summary>
        /// <typeparam name="T"> Type of the wrapped object.</typeparam>
        /// <param name="item"> The object to wrap.</param>
        /// <returns>
        ///   An IEnumerable&lt;T&gt; consisting of a single item.
        /// </returns>
        /// <see cref="http://stackoverflow.com/questions/1577822/passing-a-single-item-as-ienumerablet" />
        public static IEnumerable<T> Yield<T>(this T item)
        {
            yield return item;
        }

        public static string Join(this IEnumerable<string> source, string delimiter)
        {
            return string.Join(delimiter, source.ToArray());
        }

        public static string Join(this IEnumerable<string> source)
        {
            return source.Join("");
        }

        public static string JoinLines(this IEnumerable<string> source)
        {
            return source.Join("\r\n");
        }

        public static IEnumerable<T> GetValues<T>()
        {
            return Enum.GetValues(typeof(T)).Cast<T>();
        }

        #endregion

        #region Threads

        public static bool TryKill(this Thread thread)
        {
            try {
                thread.Abort();
                return true;
            } catch {
                return false;
            }
        }

        #endregion
    }
}

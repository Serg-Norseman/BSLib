/*
 *  "BSLib".
 *  Copyright (C) 2009-2023 by Sergey V. Zhdanovskih.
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
using System.Text;

namespace BSLib
{
    public struct EnumSet<T> : ICloneable<EnumSet<T>> where T : struct, IComparable, IFormattable, IConvertible
    {
        private ulong fData;

        private EnumSet(ulong value)
        {
            fData = value;
        }

        public static EnumSet<T> Create(params T[] args)
        {
            EnumSet<T> result = new EnumSet<T>(0);
            result.Include(args);
            return result;
        }

        public void Include(params T[] e)
        {
            if (e == null) return;

            for (int i = 0; i < e.Length; i++) {
                Include(e[i]);
            }
        }

        // the bit index is taken via ToUInt64 (so enums with underlying
        // values above 255 no longer throw OverflowException from ToByte) and
        // validated explicitly: an EnumSet covers 64 flags, values 0..63.
        private static int GetBitIndex(T elem)
        {
            ulong value = ((IConvertible)elem).ToUInt64(null);
            if (value >= 64uL) {
                throw new ArgumentOutOfRangeException("elem", "EnumSet supports enum values 0..63 only");
            }
            return (int)value;
        }

        public void Include(T elem)
        {
            int idx = GetBitIndex(elem);
            fData = (fData | (1uL << idx));
        }

        public void Exclude(T elem)
        {
            int idx = GetBitIndex(elem);
            fData = (fData & (~(1uL << idx)));
        }

        public bool Contains(T elem)
        {
            int idx = GetBitIndex(elem);
            return (fData & (1uL << idx)) > 0uL;
        }

        public bool ContainsAll(params T[] e)
        {
            if (e == null || e.Length == 0) return false;

            for (int i = 0; i < e.Length; i++) {
                if (!Contains(e[i])) {
                    return false;
                }
            }
            return true;
        }

        public bool HasIntersect(params T[] e)
        {
            if (e == null || e.Length == 0) return false;

            for (int i = 0; i < e.Length; i++) {
                if (Contains(e[i])) {
                    return true;
                }
            }
            return false;
        }

        public void Clear()
        {
            fData = 0;
        }

        public bool IsEmpty()
        {
            return (fData == 0);
        }

        public static bool operator ==(EnumSet<T> left, EnumSet<T> right)
        {
            return (left.fData == right.fData);
        }

        public static bool operator !=(EnumSet<T> left, EnumSet<T> right)
        {
            return (left.fData != right.fData);
        }

        public static EnumSet<T> operator +(EnumSet<T> left, EnumSet<T> right)
        {
            EnumSet<T> result = left;
            result.fData |= right.fData;
            return result;
        }

        public static EnumSet<T> operator -(EnumSet<T> left, EnumSet<T> right)
        {
            EnumSet<T> result = left;
            result.fData = result.fData & (~right.fData);
            return result;
        }

        public static EnumSet<T> operator *(EnumSet<T> left, EnumSet<T> right)
        {
            EnumSet<T> result = left;
            result.fData &= right.fData;
            return result;
        }

        public override string ToString()
        {
            ulong val = fData;
            ulong bt = 1;

            StringBuilder b = new StringBuilder(64);
            for (int i = 1; i <= 64; i++) {
                string sym = ((val & bt) > 0) ? "1" : "0";
                b.Insert(0, sym);
                bt = bt << 1;
            }

            return b.ToString();
        }

        public override int GetHashCode()
        {
            return fData.GetHashCode();
        }

        public override bool Equals(object obj)
        {
            if (obj is EnumSet<T> set) {
                return (fData == set.fData);
            }
            return false;
        }

        public EnumSet<T> Clone()
        {
            return new EnumSet<T>(fData);
        }
    }
}

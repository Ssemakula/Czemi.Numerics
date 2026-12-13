using System;
using PropertyChanged;

namespace Czemi.Numerics
{
    [AddINotifyPropertyChangedInterface]
    public class ValueRange<T> where T : struct, IComparable<T>
    {
        public T? Min { get; set; }
        public T? Max { get; set; }
        public bool UseRange => Min.HasValue && Max.HasValue;
        public sbyte Compare { get; set; } = ComparisonOP.Equal;

        /// <summary>
        /// Ensures the range is in a valid normalized state by assigning a single defined bound to <c>Min</c> and
        /// clearing <c>Max</c>, or by ordering the bounds so <c>Min</c> is less than or equal to <c>Max</c>.
        /// </summary>
        /// <remarks>If only <c>Max</c> is set, its value is moved to <c>Min</c>. If both bounds are set
        /// and <c>Min</c> is greater than <c>Max</c>, the values are swapped.</remarks>
        public void Normalise()
        {
            if (!Min.HasValue) { Min = Max; Max = null; }
            else if (Max.HasValue && Min.Value.CompareTo(Max.Value) > 0)
                (Max, Min) = (Min, Max);
        }

        public T GetMin() => Min.HasValue ? Min.Value : default;
        public T GetMax() => Max.HasValue ? Max.Value : default;
        public bool Contains(T value)
        {
            if (UseRange)
                return value.CompareTo(Min.Value) >= 0 && value.CompareTo(Max.Value) <= 0;
            else if (Min.HasValue)
                return value.CompareTo(Min.Value) == Compare;
            else if (Max.HasValue)
                return value.CompareTo(Max.Value) == Compare;
            else
                return true;
        }

        public override string ToString()
        {
            if (UseRange)
                return $"{Min?.ToString()} - {Max?.ToString()}";
            else if (Min.HasValue)
                return $"{Compare} {Min?.ToString()}";
            else if (Max.HasValue)
                return $"{Compare} {Max?.ToString()}";
            else
                return string.Empty;
        }
    }

    public class NumericRange : ValueRange<decimal> { }
}

namespace Czemi.Numerics
{
    /// <summary>
    /// Defines constants that represent comparison outcomes for relational operations.
    /// </summary>
    /// <remarks>Values are ordered from less-than to greater-than and include distinct constants for strict
    /// and inclusive comparisons as well as equality and inequality.</remarks>
    public class ComparisonOP
    {
        public const sbyte NotEqual = -3;
        public const sbyte LessThan = -2;
        public const sbyte LessThanOrEqual = -1;
        public const sbyte Equal = 0;
        public const sbyte GreaterThanOrEqual = 1;
        public const sbyte GreaterThan = 2;
    }
}

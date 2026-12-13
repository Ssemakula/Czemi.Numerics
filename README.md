## Numerics ##
    ValueRange<T> is a generic type that represents a range of numeric values. 
    It can be used to define a range of acceptable values for a variable or parameter. 
    The type parameter T must be a numeric type, such as int, float, double, or DateTime.

## Comparison Operations ##
    The ComparisonOP class defines constants that represent comparison outcomes for relational operations. 
    These constants can be used to specify the type of comparison to perform when working with ValueRange<T> instances.

## Methods ##
    The ValueRange<T> type provides the following methods:
    - Normalise() : Normalizes the range to a standard form, ensuring that the minimum value is less than or equal to the maximum value.
    - Contains(T value): Returns true if the specified value is within the range, otherwise false.
    - GetMin(): Returns the minimum value of the range.
    - GetMax(): Returns the maximum value of the range.
    - ToString(): Returns a string representation of the range in the format "[min, max]".

## License ##
    This code is licensed under the [MIT Licence](https://opensource.org/license/mit)
// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// How events write amounts of money: in whole units (<c>19.99</c>), or in the minor unit of the
/// subscription's currency, whatever its number of decimals (<c>1999</c> is 19.99 USD, 1999 JPY or
/// 1.999 BHD).
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<AmountsIn>))]
public readonly partial record struct AmountsIn(string Value) : IStringEnum<AmountsIn>
{
    /// <summary><c>whole_units</c></summary>
    public static AmountsIn WholeUnits { get; } = new("whole_units");

    /// <summary><c>minor_units</c></summary>
    public static AmountsIn MinorUnits { get; } = new("minor_units");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "whole_units" or "minor_units";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>whole_units</c></summary>
        public const string WholeUnits = "whole_units";

        /// <summary><c>minor_units</c></summary>
        public const string MinorUnits = "minor_units";
    }

    static AmountsIn IStringEnum<AmountsIn>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator AmountsIn(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

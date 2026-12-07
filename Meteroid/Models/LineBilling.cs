// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// How the charge a line bills recurs: <c>recurring</c>, a fee every period (a rate, seats, a
/// usage level's fee); <c>usage</c>, what the period's usage billed (a level's overage); <c>one_time</c>,
/// billed once.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<LineBilling>))]
public readonly partial record struct LineBilling(string Value) : IStringEnum<LineBilling>
{
    /// <summary><c>recurring</c></summary>
    public static LineBilling Recurring { get; } = new("recurring");

    /// <summary><c>usage</c></summary>
    public static LineBilling Usage { get; } = new("usage");

    /// <summary><c>one_time</c></summary>
    public static LineBilling OneTime { get; } = new("one_time");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "recurring" or "usage" or "one_time";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>recurring</c></summary>
        public const string Recurring = "recurring";

        /// <summary><c>usage</c></summary>
        public const string Usage = "usage";

        /// <summary><c>one_time</c></summary>
        public const string OneTime = "one_time";
    }

    static LineBilling IStringEnum<LineBilling>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator LineBilling(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

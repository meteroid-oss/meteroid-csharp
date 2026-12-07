// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// How long a cost bucket is: an hour, a day or a calendar month, cut at UTC boundaries.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<Granularity>))]
public readonly partial record struct Granularity(string Value) : IStringEnum<Granularity>
{
    /// <summary><c>hour</c></summary>
    public static Granularity Hour { get; } = new("hour");

    /// <summary><c>day</c></summary>
    public static Granularity Day { get; } = new("day");

    /// <summary><c>month</c></summary>
    public static Granularity Month { get; } = new("month");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "hour" or "day" or "month";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>hour</c></summary>
        public const string Hour = "hour";

        /// <summary><c>day</c></summary>
        public const string Day = "day";

        /// <summary><c>month</c></summary>
        public const string Month = "month";
    }

    static Granularity IStringEnum<Granularity>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator Granularity(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

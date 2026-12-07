// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// A unit of time.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<Unit>))]
public readonly partial record struct Unit(string Value) : IStringEnum<Unit>
{
    /// <summary><c>hour</c></summary>
    public static Unit Hour { get; } = new("hour");

    /// <summary><c>day</c></summary>
    public static Unit Day { get; } = new("day");

    /// <summary><c>week</c></summary>
    public static Unit Week { get; } = new("week");

    /// <summary><c>month</c></summary>
    public static Unit Month { get; } = new("month");

    /// <summary><c>year</c></summary>
    public static Unit Year { get; } = new("year");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "hour" or "day" or "week" or "month" or "year";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>hour</c></summary>
        public const string Hour = "hour";

        /// <summary><c>day</c></summary>
        public const string Day = "day";

        /// <summary><c>week</c></summary>
        public const string Week = "week";

        /// <summary><c>month</c></summary>
        public const string Month = "month";

        /// <summary><c>year</c></summary>
        public const string Year = "year";
    }

    static Unit IStringEnum<Unit>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator Unit(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

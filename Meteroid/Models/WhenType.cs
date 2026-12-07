// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// When a change takes effect: <c>immediate</c> now, prorated; <c>period_end</c> at the end of the current
/// period; <c>date</c> on <c>date</c> (cancellations only).
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<WhenType>))]
public readonly partial record struct WhenType(string Value) : IStringEnum<WhenType>
{
    /// <summary><c>immediate</c></summary>
    public static WhenType Immediate { get; } = new("immediate");

    /// <summary><c>period_end</c></summary>
    public static WhenType PeriodEnd { get; } = new("period_end");

    /// <summary><c>date</c></summary>
    public static WhenType Date { get; } = new("date");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "immediate" or "period_end" or "date";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>immediate</c></summary>
        public const string Immediate = "immediate";

        /// <summary><c>period_end</c></summary>
        public const string PeriodEnd = "period_end";

        /// <summary><c>date</c></summary>
        public const string Date = "date";
    }

    static WhenType IStringEnum<WhenType>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator WhenType(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

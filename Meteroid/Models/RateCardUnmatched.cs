// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What usage no key rates does.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<RateCardUnmatched>))]
public readonly partial record struct RateCardUnmatched(string Value) : IStringEnum<RateCardUnmatched>
{
    /// <summary><c>HOLD</c></summary>
    public static RateCardUnmatched Hold { get; } = new("HOLD");

    /// <summary><c>IGNORE</c></summary>
    public static RateCardUnmatched Ignore { get; } = new("IGNORE");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "HOLD" or "IGNORE";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>HOLD</c></summary>
        public const string Hold = "HOLD";

        /// <summary><c>IGNORE</c></summary>
        public const string Ignore = "IGNORE";
    }

    static RateCardUnmatched IStringEnum<RateCardUnmatched>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator RateCardUnmatched(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

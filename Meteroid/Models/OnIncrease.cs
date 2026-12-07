// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// When an increase of a subscription's count takes effect: <c>immediately</c> (the default), billed
/// as the change's collection mode says; <c>next_period</c>, from the next renewal, nothing billed
/// now.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<OnIncrease>))]
public readonly partial record struct OnIncrease(string Value) : IStringEnum<OnIncrease>
{
    /// <summary><c>immediately</c></summary>
    public static OnIncrease Immediately { get; } = new("immediately");

    /// <summary><c>next_period</c></summary>
    public static OnIncrease NextPeriod { get; } = new("next_period");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "immediately" or "next_period";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>immediately</c></summary>
        public const string Immediately = "immediately";

        /// <summary><c>next_period</c></summary>
        public const string NextPeriod = "next_period";
    }

    static OnIncrease IStringEnum<OnIncrease>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator OnIncrease(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

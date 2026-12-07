// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// When a decrease of a subscription's count takes effect: <c>at_period_end</c> (the default), the
/// count billed until the next renewal; <c>immediately</c>, the unused time given back.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<OnDecrease>))]
public readonly partial record struct OnDecrease(string Value) : IStringEnum<OnDecrease>
{
    /// <summary><c>at_period_end</c></summary>
    public static OnDecrease AtPeriodEnd { get; } = new("at_period_end");

    /// <summary><c>immediately</c></summary>
    public static OnDecrease Immediately { get; } = new("immediately");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "at_period_end" or "immediately";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>at_period_end</c></summary>
        public const string AtPeriodEnd = "at_period_end";

        /// <summary><c>immediately</c></summary>
        public const string Immediately = "immediately";
    }

    static OnDecrease IStringEnum<OnDecrease>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator OnDecrease(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

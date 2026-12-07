// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// How a tiered price reads its tiers: <c>graduated</c>, each unit at the price of the tier it falls
/// in; <c>volume</c>, every unit at the price of the tier the whole quantity falls in.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<TierMode>))]
public readonly partial record struct TierMode(string Value) : IStringEnum<TierMode>
{
    /// <summary><c>graduated</c></summary>
    public static TierMode Graduated { get; } = new("graduated");

    /// <summary><c>volume</c></summary>
    public static TierMode Volume { get; } = new("volume");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "graduated" or "volume";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>graduated</c></summary>
        public const string Graduated = "graduated";

        /// <summary><c>volume</c></summary>
        public const string Volume = "volume";
    }

    static TierMode IStringEnum<TierMode>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator TierMode(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

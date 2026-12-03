// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What a rollout does to one of a subscription's prices.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<PriceLineChange>))]
public readonly partial record struct PriceLineChange(string Value) : IStringEnum<PriceLineChange>
{
    /// <summary><c>REPRICED</c></summary>
    public static PriceLineChange Repriced { get; } = new("REPRICED");

    /// <summary><c>KEPT</c></summary>
    public static PriceLineChange Kept { get; } = new("KEPT");

    /// <summary><c>ADDED</c></summary>
    public static PriceLineChange Added { get; } = new("ADDED");

    /// <summary><c>REMOVED</c></summary>
    public static PriceLineChange Removed { get; } = new("REMOVED");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "REPRICED" or "KEPT" or "ADDED" or "REMOVED";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>REPRICED</c></summary>
        public const string Repriced = "REPRICED";

        /// <summary><c>KEPT</c></summary>
        public const string Kept = "KEPT";

        /// <summary><c>ADDED</c></summary>
        public const string Added = "ADDED";

        /// <summary><c>REMOVED</c></summary>
        public const string Removed = "REMOVED";
    }

    static PriceLineChange IStringEnum<PriceLineChange>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator PriceLineChange(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

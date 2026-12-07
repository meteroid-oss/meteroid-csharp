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
    /// <summary><c>repriced</c></summary>
    public static PriceLineChange Repriced { get; } = new("repriced");

    /// <summary><c>kept</c></summary>
    public static PriceLineChange Kept { get; } = new("kept");

    /// <summary><c>added</c></summary>
    public static PriceLineChange Added { get; } = new("added");

    /// <summary><c>removed</c></summary>
    public static PriceLineChange Removed { get; } = new("removed");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "repriced" or "kept" or "added" or "removed";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>repriced</c></summary>
        public const string Repriced = "repriced";

        /// <summary><c>kept</c></summary>
        public const string Kept = "kept";

        /// <summary><c>added</c></summary>
        public const string Added = "added";

        /// <summary><c>removed</c></summary>
        public const string Removed = "removed";
    }

    static PriceLineChange IStringEnum<PriceLineChange>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator PriceLineChange(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

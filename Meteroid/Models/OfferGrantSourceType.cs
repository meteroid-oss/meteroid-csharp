// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// How an offer came to the subscription: <c>plan</c> its plan's start offer; <c>catalog</c> a catalog
/// offer named for it; <c>coupon</c> a coupon's code; <c>retention</c> the cancel flow; <c>quote</c> the quote
/// it was converted from.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<OfferGrantSourceType>))]
public readonly partial record struct OfferGrantSourceType(string Value) : IStringEnum<OfferGrantSourceType>
{
    /// <summary><c>plan</c></summary>
    public static OfferGrantSourceType Plan { get; } = new("plan");

    /// <summary><c>catalog</c></summary>
    public static OfferGrantSourceType Catalog { get; } = new("catalog");

    /// <summary><c>coupon</c></summary>
    public static OfferGrantSourceType Coupon { get; } = new("coupon");

    /// <summary><c>retention</c></summary>
    public static OfferGrantSourceType Retention { get; } = new("retention");

    /// <summary><c>quote</c></summary>
    public static OfferGrantSourceType Quote { get; } = new("quote");

    /// <summary><c>phase</c></summary>
    public static OfferGrantSourceType Phase { get; } = new("phase");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "plan" or "catalog" or "coupon" or "retention" or "quote" or "phase";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>plan</c></summary>
        public const string Plan = "plan";

        /// <summary><c>catalog</c></summary>
        public const string Catalog = "catalog";

        /// <summary><c>coupon</c></summary>
        public const string Coupon = "coupon";

        /// <summary><c>retention</c></summary>
        public const string Retention = "retention";

        /// <summary><c>quote</c></summary>
        public const string Quote = "quote";

        /// <summary><c>phase</c></summary>
        public const string Phase = "phase";
    }

    static OfferGrantSourceType IStringEnum<OfferGrantSourceType>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator OfferGrantSourceType(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

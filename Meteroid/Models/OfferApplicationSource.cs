// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// How an offer came to a subscription.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<OfferApplicationSource>))]
public readonly partial record struct OfferApplicationSource(string Value) : IStringEnum<OfferApplicationSource>
{
    /// <summary><c>PLAN</c></summary>
    public static OfferApplicationSource Plan { get; } = new("PLAN");

    /// <summary><c>CATALOG</c></summary>
    public static OfferApplicationSource Catalog { get; } = new("CATALOG");

    /// <summary><c>COUPON</c></summary>
    public static OfferApplicationSource Coupon { get; } = new("COUPON");

    /// <summary><c>RETENTION</c></summary>
    public static OfferApplicationSource Retention { get; } = new("RETENTION");

    /// <summary><c>QUOTE</c></summary>
    public static OfferApplicationSource Quote { get; } = new("QUOTE");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "PLAN" or "CATALOG" or "COUPON" or "RETENTION" or "QUOTE";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>PLAN</c></summary>
        public const string Plan = "PLAN";

        /// <summary><c>CATALOG</c></summary>
        public const string Catalog = "CATALOG";

        /// <summary><c>COUPON</c></summary>
        public const string Coupon = "COUPON";

        /// <summary><c>RETENTION</c></summary>
        public const string Retention = "RETENTION";

        /// <summary><c>QUOTE</c></summary>
        public const string Quote = "QUOTE";
    }

    static OfferApplicationSource IStringEnum<OfferApplicationSource>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator OfferApplicationSource(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Whom an offer is given once: once per <c>offer</c>, per <c>plan</c>, per <c>product_family</c> (a customer's
/// subscriptions to any plan of the family), or <c>unlimited</c>.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<OfferOncePer>))]
public readonly partial record struct OfferOncePer(string Value) : IStringEnum<OfferOncePer>
{
    /// <summary><c>offer</c></summary>
    public static OfferOncePer Offer { get; } = new("offer");

    /// <summary><c>plan</c></summary>
    public static OfferOncePer Plan { get; } = new("plan");

    /// <summary><c>product_family</c></summary>
    public static OfferOncePer ProductFamily { get; } = new("product_family");

    /// <summary><c>unlimited</c></summary>
    public static OfferOncePer Unlimited { get; } = new("unlimited");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "offer" or "plan" or "product_family" or "unlimited";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>offer</c></summary>
        public const string Offer = "offer";

        /// <summary><c>plan</c></summary>
        public const string Plan = "plan";

        /// <summary><c>product_family</c></summary>
        public const string ProductFamily = "product_family";

        /// <summary><c>unlimited</c></summary>
        public const string Unlimited = "unlimited";
    }

    static OfferOncePer IStringEnum<OfferOncePer>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator OfferOncePer(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

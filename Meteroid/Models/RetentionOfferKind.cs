// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// One of the known values below, or any other string a newer API version sends.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<RetentionOfferKind>))]
public readonly partial record struct RetentionOfferKind(string Value) : IStringEnum<RetentionOfferKind>
{
    /// <summary><c>coupon</c></summary>
    public static RetentionOfferKind Coupon { get; } = new("coupon");

    /// <summary><c>plan_change</c></summary>
    public static RetentionOfferKind PlanChange { get; } = new("plan_change");

    /// <summary><c>contact</c></summary>
    public static RetentionOfferKind Contact { get; } = new("contact");

    /// <summary><c>catalog_offer</c></summary>
    public static RetentionOfferKind CatalogOffer { get; } = new("catalog_offer");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "coupon" or "plan_change" or "contact" or "catalog_offer";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>coupon</c></summary>
        public const string Coupon = "coupon";

        /// <summary><c>plan_change</c></summary>
        public const string PlanChange = "plan_change";

        /// <summary><c>contact</c></summary>
        public const string Contact = "contact";

        /// <summary><c>catalog_offer</c></summary>
        public const string CatalogOffer = "catalog_offer";
    }

    static RetentionOfferKind IStringEnum<RetentionOfferKind>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator RetentionOfferKind(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

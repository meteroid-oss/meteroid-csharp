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
    /// <summary><c>COUPON</c></summary>
    public static RetentionOfferKind Coupon { get; } = new("COUPON");

    /// <summary><c>PLAN_CHANGE</c></summary>
    public static RetentionOfferKind PlanChange { get; } = new("PLAN_CHANGE");

    /// <summary><c>CONTACT</c></summary>
    public static RetentionOfferKind Contact { get; } = new("CONTACT");

    /// <summary><c>CATALOG_OFFER</c></summary>
    public static RetentionOfferKind CatalogOffer { get; } = new("CATALOG_OFFER");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "COUPON" or "PLAN_CHANGE" or "CONTACT" or "CATALOG_OFFER";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>COUPON</c></summary>
        public const string Coupon = "COUPON";

        /// <summary><c>PLAN_CHANGE</c></summary>
        public const string PlanChange = "PLAN_CHANGE";

        /// <summary><c>CONTACT</c></summary>
        public const string Contact = "CONTACT";

        /// <summary><c>CATALOG_OFFER</c></summary>
        public const string CatalogOffer = "CATALOG_OFFER";
    }

    static RetentionOfferKind IStringEnum<RetentionOfferKind>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator RetentionOfferKind(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

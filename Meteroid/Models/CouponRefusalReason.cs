// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What a <c>not_redeemable</c> or <c>not_applicable</c> refusal is about: <c>not_yet_valid</c>, <c>expired</c>,
/// <c>archived</c> (the coupon or its offer), <c>disabled</c>, <c>limit_reached</c>; <c>plan</c>, <c>add_ons</c>,
/// <c>currency</c> (credit in another), <c>no_amount_in</c> (a fixed amount missing in the currency),
/// <c>trial</c> (an offer with a trial on a running subscription), <c>ends_before</c> (the subscription
/// ends before its discounts would start).
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<CouponRefusalReason>))]
public readonly partial record struct CouponRefusalReason(string Value) : IStringEnum<CouponRefusalReason>
{
    /// <summary><c>not_yet_valid</c></summary>
    public static CouponRefusalReason NotYetValid { get; } = new("not_yet_valid");

    /// <summary><c>expired</c></summary>
    public static CouponRefusalReason Expired { get; } = new("expired");

    /// <summary><c>archived</c></summary>
    public static CouponRefusalReason Archived { get; } = new("archived");

    /// <summary><c>disabled</c></summary>
    public static CouponRefusalReason Disabled { get; } = new("disabled");

    /// <summary><c>limit_reached</c></summary>
    public static CouponRefusalReason LimitReached { get; } = new("limit_reached");

    /// <summary><c>plan</c></summary>
    public static CouponRefusalReason Plan { get; } = new("plan");

    /// <summary><c>add_ons</c></summary>
    public static CouponRefusalReason AddOns { get; } = new("add_ons");

    /// <summary><c>currency</c></summary>
    public static CouponRefusalReason Currency { get; } = new("currency");

    /// <summary><c>no_amount_in</c></summary>
    public static CouponRefusalReason NoAmountIn { get; } = new("no_amount_in");

    /// <summary><c>trial</c></summary>
    public static CouponRefusalReason Trial { get; } = new("trial");

    /// <summary><c>ends_before</c></summary>
    public static CouponRefusalReason EndsBefore { get; } = new("ends_before");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown =>
        Value
            is "not_yet_valid"
                or "expired"
                or "archived"
                or "disabled"
                or "limit_reached"
                or "plan"
                or "add_ons"
                or "currency"
                or "no_amount_in"
                or "trial"
                or "ends_before";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>not_yet_valid</c></summary>
        public const string NotYetValid = "not_yet_valid";

        /// <summary><c>expired</c></summary>
        public const string Expired = "expired";

        /// <summary><c>archived</c></summary>
        public const string Archived = "archived";

        /// <summary><c>disabled</c></summary>
        public const string Disabled = "disabled";

        /// <summary><c>limit_reached</c></summary>
        public const string LimitReached = "limit_reached";

        /// <summary><c>plan</c></summary>
        public const string Plan = "plan";

        /// <summary><c>add_ons</c></summary>
        public const string AddOns = "add_ons";

        /// <summary><c>currency</c></summary>
        public const string Currency = "currency";

        /// <summary><c>no_amount_in</c></summary>
        public const string NoAmountIn = "no_amount_in";

        /// <summary><c>trial</c></summary>
        public const string Trial = "trial";

        /// <summary><c>ends_before</c></summary>
        public const string EndsBefore = "ends_before";
    }

    static CouponRefusalReason IStringEnum<CouponRefusalReason>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator CouponRefusalReason(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

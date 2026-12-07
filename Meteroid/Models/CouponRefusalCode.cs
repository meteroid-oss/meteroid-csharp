// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Why a code is refused: <c>not_found</c> no live coupon has it; <c>ambiguous</c> several match it, none
/// exactly; <c>not_redeemable</c> not now (see <c>reason</c>); <c>already_redeemed</c> the customer already
/// redeemed it, or had its offer; <c>already_applied</c> its offer is already the subscription's;
/// <c>not_eligible</c> the customer is outside its eligibility; <c>not_applicable</c> not for this
/// purchase (see <c>reason</c>).
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<CouponRefusalCode>))]
public readonly partial record struct CouponRefusalCode(string Value) : IStringEnum<CouponRefusalCode>
{
    /// <summary><c>not_found</c></summary>
    public static CouponRefusalCode NotFound { get; } = new("not_found");

    /// <summary><c>ambiguous</c></summary>
    public static CouponRefusalCode Ambiguous { get; } = new("ambiguous");

    /// <summary><c>not_redeemable</c></summary>
    public static CouponRefusalCode NotRedeemable { get; } = new("not_redeemable");

    /// <summary><c>already_redeemed</c></summary>
    public static CouponRefusalCode AlreadyRedeemed { get; } = new("already_redeemed");

    /// <summary><c>already_applied</c></summary>
    public static CouponRefusalCode AlreadyApplied { get; } = new("already_applied");

    /// <summary><c>not_eligible</c></summary>
    public static CouponRefusalCode NotEligible { get; } = new("not_eligible");

    /// <summary><c>not_applicable</c></summary>
    public static CouponRefusalCode NotApplicable { get; } = new("not_applicable");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown =>
        Value
            is "not_found"
                or "ambiguous"
                or "not_redeemable"
                or "already_redeemed"
                or "already_applied"
                or "not_eligible"
                or "not_applicable";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>not_found</c></summary>
        public const string NotFound = "not_found";

        /// <summary><c>ambiguous</c></summary>
        public const string Ambiguous = "ambiguous";

        /// <summary><c>not_redeemable</c></summary>
        public const string NotRedeemable = "not_redeemable";

        /// <summary><c>already_redeemed</c></summary>
        public const string AlreadyRedeemed = "already_redeemed";

        /// <summary><c>already_applied</c></summary>
        public const string AlreadyApplied = "already_applied";

        /// <summary><c>not_eligible</c></summary>
        public const string NotEligible = "not_eligible";

        /// <summary><c>not_applicable</c></summary>
        public const string NotApplicable = "not_applicable";
    }

    static CouponRefusalCode IStringEnum<CouponRefusalCode>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator CouponRefusalCode(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// A coupon's state as a list filters it: <c>active</c>, redeemable (not disabled, expired, used up
/// or archived); <c>inactive</c>, disabled, expired or used up but not archived; <c>archived</c>.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<CouponStatus>))]
public readonly partial record struct CouponStatus(string Value) : IStringEnum<CouponStatus>
{
    /// <summary><c>active</c></summary>
    public static CouponStatus Active { get; } = new("active");

    /// <summary><c>inactive</c></summary>
    public static CouponStatus Inactive { get; } = new("inactive");

    /// <summary><c>archived</c></summary>
    public static CouponStatus Archived { get; } = new("archived");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "active" or "inactive" or "archived";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>active</c></summary>
        public const string Active = "active";

        /// <summary><c>inactive</c></summary>
        public const string Inactive = "inactive";

        /// <summary><c>archived</c></summary>
        public const string Archived = "archived";
    }

    static CouponStatus IStringEnum<CouponStatus>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator CouponStatus(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

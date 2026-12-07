// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Where a code's redemption stands: <c>active</c> it discounts, or the grants of its offer run or
/// are to come; <c>ended</c> its discount is over or was ended, or every grant of its offer ended;
/// <c>withdrawn</c> its subscription never started.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<AppliedCouponStatus>))]
public readonly partial record struct AppliedCouponStatus(string Value) : IStringEnum<AppliedCouponStatus>
{
    /// <summary><c>active</c></summary>
    public static AppliedCouponStatus Active { get; } = new("active");

    /// <summary><c>ended</c></summary>
    public static AppliedCouponStatus Ended { get; } = new("ended");

    /// <summary><c>withdrawn</c></summary>
    public static AppliedCouponStatus Withdrawn { get; } = new("withdrawn");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "active" or "ended" or "withdrawn";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>active</c></summary>
        public const string Active = "active";

        /// <summary><c>ended</c></summary>
        public const string Ended = "ended";

        /// <summary><c>withdrawn</c></summary>
        public const string Withdrawn = "withdrawn";
    }

    static AppliedCouponStatus IStringEnum<AppliedCouponStatus>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator AppliedCouponStatus(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

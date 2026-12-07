// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Why a grant ended: <c>withdrawn</c> its subscription never started; <c>subscription_ended</c> its
/// subscription ended; <c>window_ended</c> its window is over; <c>revoked</c> ended early on request;
/// <c>plan_changed</c> its subscription moved off the plans its coupon is restricted to.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<OfferGrantEndReason>))]
public readonly partial record struct OfferGrantEndReason(string Value) : IStringEnum<OfferGrantEndReason>
{
    /// <summary><c>withdrawn</c></summary>
    public static OfferGrantEndReason Withdrawn { get; } = new("withdrawn");

    /// <summary><c>subscription_ended</c></summary>
    public static OfferGrantEndReason SubscriptionEnded { get; } = new("subscription_ended");

    /// <summary><c>window_ended</c></summary>
    public static OfferGrantEndReason WindowEnded { get; } = new("window_ended");

    /// <summary><c>revoked</c></summary>
    public static OfferGrantEndReason Revoked { get; } = new("revoked");

    /// <summary><c>plan_changed</c></summary>
    public static OfferGrantEndReason PlanChanged { get; } = new("plan_changed");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown =>
        Value is "withdrawn" or "subscription_ended" or "window_ended" or "revoked" or "plan_changed";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>withdrawn</c></summary>
        public const string Withdrawn = "withdrawn";

        /// <summary><c>subscription_ended</c></summary>
        public const string SubscriptionEnded = "subscription_ended";

        /// <summary><c>window_ended</c></summary>
        public const string WindowEnded = "window_ended";

        /// <summary><c>revoked</c></summary>
        public const string Revoked = "revoked";

        /// <summary><c>plan_changed</c></summary>
        public const string PlanChanged = "plan_changed";
    }

    static OfferGrantEndReason IStringEnum<OfferGrantEndReason>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator OfferGrantEndReason(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

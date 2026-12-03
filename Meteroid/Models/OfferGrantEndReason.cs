// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Why a grant ended.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<OfferGrantEndReason>))]
public readonly partial record struct OfferGrantEndReason(string Value) : IStringEnum<OfferGrantEndReason>
{
    /// <summary><c>WITHDRAWN</c></summary>
    public static OfferGrantEndReason Withdrawn { get; } = new("WITHDRAWN");

    /// <summary><c>SUBSCRIPTION_ENDED</c></summary>
    public static OfferGrantEndReason SubscriptionEnded { get; } = new("SUBSCRIPTION_ENDED");

    /// <summary><c>WINDOW_ENDED</c></summary>
    public static OfferGrantEndReason WindowEnded { get; } = new("WINDOW_ENDED");

    /// <summary><c>REVOKED</c></summary>
    public static OfferGrantEndReason Revoked { get; } = new("REVOKED");

    /// <summary><c>PLAN_CHANGED</c></summary>
    public static OfferGrantEndReason PlanChanged { get; } = new("PLAN_CHANGED");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown =>
        Value is "WITHDRAWN" or "SUBSCRIPTION_ENDED" or "WINDOW_ENDED" or "REVOKED" or "PLAN_CHANGED";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>WITHDRAWN</c></summary>
        public const string Withdrawn = "WITHDRAWN";

        /// <summary><c>SUBSCRIPTION_ENDED</c></summary>
        public const string SubscriptionEnded = "SUBSCRIPTION_ENDED";

        /// <summary><c>WINDOW_ENDED</c></summary>
        public const string WindowEnded = "WINDOW_ENDED";

        /// <summary><c>REVOKED</c></summary>
        public const string Revoked = "REVOKED";

        /// <summary><c>PLAN_CHANGED</c></summary>
        public const string PlanChanged = "PLAN_CHANGED";
    }

    static OfferGrantEndReason IStringEnum<OfferGrantEndReason>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator OfferGrantEndReason(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

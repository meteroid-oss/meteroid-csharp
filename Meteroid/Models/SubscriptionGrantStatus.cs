// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Where a subscription's grant stands: <c>scheduled</c> its window, or the subscription, has not
/// started; <c>active</c>; <c>ended</c> its window is over, it was ended early, or it ended with the
/// subscription; <c>withdrawn</c> the subscription never started.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<SubscriptionGrantStatus>))]
public readonly partial record struct SubscriptionGrantStatus(string Value) : IStringEnum<SubscriptionGrantStatus>
{
    /// <summary><c>scheduled</c></summary>
    public static SubscriptionGrantStatus Scheduled { get; } = new("scheduled");

    /// <summary><c>active</c></summary>
    public static SubscriptionGrantStatus Active { get; } = new("active");

    /// <summary><c>ended</c></summary>
    public static SubscriptionGrantStatus Ended { get; } = new("ended");

    /// <summary><c>withdrawn</c></summary>
    public static SubscriptionGrantStatus Withdrawn { get; } = new("withdrawn");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "scheduled" or "active" or "ended" or "withdrawn";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>scheduled</c></summary>
        public const string Scheduled = "scheduled";

        /// <summary><c>active</c></summary>
        public const string Active = "active";

        /// <summary><c>ended</c></summary>
        public const string Ended = "ended";

        /// <summary><c>withdrawn</c></summary>
        public const string Withdrawn = "withdrawn";
    }

    static SubscriptionGrantStatus IStringEnum<SubscriptionGrantStatus>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator SubscriptionGrantStatus(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

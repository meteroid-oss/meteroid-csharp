// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Where the subscription is in its life: <c>pending_activation</c> before its start, or waiting for
/// its checkout or a manual activation; <c>trial_active</c> in its trial; <c>active</c> billing;
/// <c>trial_expired</c> a free trial ended without the checkout that starts billing; <c>cancelled</c>
/// ended by a cancellation; <c>aborted</c> cancelled before it was ever active; <c>completed</c> ended on
/// its end date.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<SubscriptionStatus>))]
public readonly partial record struct SubscriptionStatus(string Value) : IStringEnum<SubscriptionStatus>
{
    /// <summary><c>pending_activation</c></summary>
    public static SubscriptionStatus PendingActivation { get; } = new("pending_activation");

    /// <summary><c>trial_active</c></summary>
    public static SubscriptionStatus TrialActive { get; } = new("trial_active");

    /// <summary><c>active</c></summary>
    public static SubscriptionStatus Active { get; } = new("active");

    /// <summary><c>trial_expired</c></summary>
    public static SubscriptionStatus TrialExpired { get; } = new("trial_expired");

    /// <summary><c>cancelled</c></summary>
    public static SubscriptionStatus Cancelled { get; } = new("cancelled");

    /// <summary><c>aborted</c></summary>
    public static SubscriptionStatus Aborted { get; } = new("aborted");

    /// <summary><c>completed</c></summary>
    public static SubscriptionStatus Completed { get; } = new("completed");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown =>
        Value
            is "pending_activation"
                or "trial_active"
                or "active"
                or "trial_expired"
                or "cancelled"
                or "aborted"
                or "completed";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>pending_activation</c></summary>
        public const string PendingActivation = "pending_activation";

        /// <summary><c>trial_active</c></summary>
        public const string TrialActive = "trial_active";

        /// <summary><c>active</c></summary>
        public const string Active = "active";

        /// <summary><c>trial_expired</c></summary>
        public const string TrialExpired = "trial_expired";

        /// <summary><c>cancelled</c></summary>
        public const string Cancelled = "cancelled";

        /// <summary><c>aborted</c></summary>
        public const string Aborted = "aborted";

        /// <summary><c>completed</c></summary>
        public const string Completed = "completed";
    }

    static SubscriptionStatus IStringEnum<SubscriptionStatus>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator SubscriptionStatus(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

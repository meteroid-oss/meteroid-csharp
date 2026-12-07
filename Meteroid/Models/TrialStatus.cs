// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Where a subscription's trial stands: <c>active</c> running; <c>converted</c> billing started;
/// <c>cancelled</c> the subscription ended with it; <c>switched</c> it moved plan; <c>awaiting_payment</c>
/// converted without a payment method, billing waiting for its opening invoice's payment;
/// <c>awaiting_decision</c> ended with nothing billed until it is decided.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<TrialStatus>))]
public readonly partial record struct TrialStatus(string Value) : IStringEnum<TrialStatus>
{
    /// <summary><c>active</c></summary>
    public static TrialStatus Active { get; } = new("active");

    /// <summary><c>converted</c></summary>
    public static TrialStatus Converted { get; } = new("converted");

    /// <summary><c>cancelled</c></summary>
    public static TrialStatus Cancelled { get; } = new("cancelled");

    /// <summary><c>switched</c></summary>
    public static TrialStatus Switched { get; } = new("switched");

    /// <summary><c>awaiting_payment</c></summary>
    public static TrialStatus AwaitingPayment { get; } = new("awaiting_payment");

    /// <summary><c>awaiting_decision</c></summary>
    public static TrialStatus AwaitingDecision { get; } = new("awaiting_decision");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown =>
        Value is "active" or "converted" or "cancelled" or "switched" or "awaiting_payment" or "awaiting_decision";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>active</c></summary>
        public const string Active = "active";

        /// <summary><c>converted</c></summary>
        public const string Converted = "converted";

        /// <summary><c>cancelled</c></summary>
        public const string Cancelled = "cancelled";

        /// <summary><c>switched</c></summary>
        public const string Switched = "switched";

        /// <summary><c>awaiting_payment</c></summary>
        public const string AwaitingPayment = "awaiting_payment";

        /// <summary><c>awaiting_decision</c></summary>
        public const string AwaitingDecision = "awaiting_decision";
    }

    static TrialStatus IStringEnum<TrialStatus>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator TrialStatus(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

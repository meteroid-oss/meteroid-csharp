// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// How a trial ended.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<TrialEndOutcome>))]
public readonly partial record struct TrialEndOutcome(string Value) : IStringEnum<TrialEndOutcome>
{
    /// <summary><c>CONVERTED</c></summary>
    public static TrialEndOutcome Converted { get; } = new("CONVERTED");

    /// <summary><c>CANCELLED</c></summary>
    public static TrialEndOutcome Cancelled { get; } = new("CANCELLED");

    /// <summary><c>SWITCHED</c></summary>
    public static TrialEndOutcome Switched { get; } = new("SWITCHED");

    /// <summary><c>AWAITING_PAYMENT</c></summary>
    public static TrialEndOutcome AwaitingPayment { get; } = new("AWAITING_PAYMENT");

    /// <summary><c>AWAITING_DECISION</c></summary>
    public static TrialEndOutcome AwaitingDecision { get; } = new("AWAITING_DECISION");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown =>
        Value is "CONVERTED" or "CANCELLED" or "SWITCHED" or "AWAITING_PAYMENT" or "AWAITING_DECISION";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>CONVERTED</c></summary>
        public const string Converted = "CONVERTED";

        /// <summary><c>CANCELLED</c></summary>
        public const string Cancelled = "CANCELLED";

        /// <summary><c>SWITCHED</c></summary>
        public const string Switched = "SWITCHED";

        /// <summary><c>AWAITING_PAYMENT</c></summary>
        public const string AwaitingPayment = "AWAITING_PAYMENT";

        /// <summary><c>AWAITING_DECISION</c></summary>
        public const string AwaitingDecision = "AWAITING_DECISION";
    }

    static TrialEndOutcome IStringEnum<TrialEndOutcome>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator TrialEndOutcome(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

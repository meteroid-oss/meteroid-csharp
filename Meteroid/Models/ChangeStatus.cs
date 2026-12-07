// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Where a change made stands: <c>applied</c> in force; <c>scheduled</c> waiting for <c>effective_date</c> (see
/// the subscription's <c>schedule</c>); <c>pending_payment</c> waiting for the payment of
/// <c>awaiting_payment</c>, the invoice billing it, and applied once that invoice is paid;
/// <c>checkout_required</c> not made yet, made once the customer pays <c>checkout</c>.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<ChangeStatus>))]
public readonly partial record struct ChangeStatus(string Value) : IStringEnum<ChangeStatus>
{
    /// <summary><c>applied</c></summary>
    public static ChangeStatus Applied { get; } = new("applied");

    /// <summary><c>scheduled</c></summary>
    public static ChangeStatus Scheduled { get; } = new("scheduled");

    /// <summary><c>pending_payment</c></summary>
    public static ChangeStatus PendingPayment { get; } = new("pending_payment");

    /// <summary><c>checkout_required</c></summary>
    public static ChangeStatus CheckoutRequired { get; } = new("checkout_required");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "applied" or "scheduled" or "pending_payment" or "checkout_required";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>applied</c></summary>
        public const string Applied = "applied";

        /// <summary><c>scheduled</c></summary>
        public const string Scheduled = "scheduled";

        /// <summary><c>pending_payment</c></summary>
        public const string PendingPayment = "pending_payment";

        /// <summary><c>checkout_required</c></summary>
        public const string CheckoutRequired = "checkout_required";
    }

    static ChangeStatus IStringEnum<ChangeStatus>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator ChangeStatus(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Where a top-up stands: <c>succeeded</c> (paid, the credit granted), <c>pending</c> (the charge is
/// settling), <c>requires_customer_action</c> (the customer authenticates or pays at <c>checkout_url</c>)
/// or <c>awaiting_payment</c> (the invoice is issued; the credit is granted once it is paid).
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<TopUpStatus>))]
public readonly partial record struct TopUpStatus(string Value) : IStringEnum<TopUpStatus>
{
    /// <summary><c>succeeded</c></summary>
    public static TopUpStatus Succeeded { get; } = new("succeeded");

    /// <summary><c>pending</c></summary>
    public static TopUpStatus Pending { get; } = new("pending");

    /// <summary><c>requires_customer_action</c></summary>
    public static TopUpStatus RequiresCustomerAction { get; } = new("requires_customer_action");

    /// <summary><c>awaiting_payment</c></summary>
    public static TopUpStatus AwaitingPayment { get; } = new("awaiting_payment");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "succeeded" or "pending" or "requires_customer_action" or "awaiting_payment";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>succeeded</c></summary>
        public const string Succeeded = "succeeded";

        /// <summary><c>pending</c></summary>
        public const string Pending = "pending";

        /// <summary><c>requires_customer_action</c></summary>
        public const string RequiresCustomerAction = "requires_customer_action";

        /// <summary><c>awaiting_payment</c></summary>
        public const string AwaitingPayment = "awaiting_payment";
    }

    static TopUpStatus IStringEnum<TopUpStatus>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator TopUpStatus(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

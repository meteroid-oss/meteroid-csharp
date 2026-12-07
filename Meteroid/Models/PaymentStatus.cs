// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What is paid of an invoice: <c>unpaid</c>, <c>partially_paid</c>, <c>paid</c>; <c>errored</c>, its last payment
/// failed; <c>processing</c>, a payment is accepted by the provider, not settled yet (direct debit);
/// <c>carried</c>, below the minimum charge, owed on the customer's next invoice and paid with it.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<PaymentStatus>))]
public readonly partial record struct PaymentStatus(string Value) : IStringEnum<PaymentStatus>
{
    /// <summary><c>unpaid</c></summary>
    public static PaymentStatus Unpaid { get; } = new("unpaid");

    /// <summary><c>partially_paid</c></summary>
    public static PaymentStatus PartiallyPaid { get; } = new("partially_paid");

    /// <summary><c>paid</c></summary>
    public static PaymentStatus Paid { get; } = new("paid");

    /// <summary><c>errored</c></summary>
    public static PaymentStatus Errored { get; } = new("errored");

    /// <summary><c>processing</c></summary>
    public static PaymentStatus Processing { get; } = new("processing");

    /// <summary><c>carried</c></summary>
    public static PaymentStatus Carried { get; } = new("carried");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "unpaid" or "partially_paid" or "paid" or "errored" or "processing" or "carried";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>unpaid</c></summary>
        public const string Unpaid = "unpaid";

        /// <summary><c>partially_paid</c></summary>
        public const string PartiallyPaid = "partially_paid";

        /// <summary><c>paid</c></summary>
        public const string Paid = "paid";

        /// <summary><c>errored</c></summary>
        public const string Errored = "errored";

        /// <summary><c>processing</c></summary>
        public const string Processing = "processing";

        /// <summary><c>carried</c></summary>
        public const string Carried = "carried";
    }

    static PaymentStatus IStringEnum<PaymentStatus>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator PaymentStatus(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// <c>payment</c>, money received for the invoice; <c>refund</c>, money given back from a payment.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<PaymentType>))]
public readonly partial record struct PaymentType(string Value) : IStringEnum<PaymentType>
{
    /// <summary><c>payment</c></summary>
    public static PaymentType Payment { get; } = new("payment");

    /// <summary><c>refund</c></summary>
    public static PaymentType Refund { get; } = new("refund");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "payment" or "refund";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>payment</c></summary>
        public const string Payment = "payment";

        /// <summary><c>refund</c></summary>
        public const string Refund = "refund";
    }

    static PaymentType IStringEnum<PaymentType>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator PaymentType(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

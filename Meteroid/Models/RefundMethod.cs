// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// How a refund note's money goes back: <c>payment_method</c>, refunded by the payment provider on the
/// payment it was collected by; <c>external</c>, given back outside Meteroid (a transfer), recorded
/// as done.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<RefundMethod>))]
public readonly partial record struct RefundMethod(string Value) : IStringEnum<RefundMethod>
{
    /// <summary><c>payment_method</c></summary>
    public static RefundMethod PaymentMethod { get; } = new("payment_method");

    /// <summary><c>external</c></summary>
    public static RefundMethod External { get; } = new("external");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "payment_method" or "external";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>payment_method</c></summary>
        public const string PaymentMethod = "payment_method";

        /// <summary><c>external</c></summary>
        public const string External = "external";
    }

    static RefundMethod IStringEnum<RefundMethod>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator RefundMethod(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

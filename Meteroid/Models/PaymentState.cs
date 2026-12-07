// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Where a payment is: <c>ready</c>, to be sent to the provider; <c>pending</c>, waiting for the provider;
/// <c>settled</c>; <c>cancelled</c>; <c>failed</c>; <c>refunded</c>, settled then wholly clawed back (a refund, a
/// chargeback, a lost dispute).
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<PaymentState>))]
public readonly partial record struct PaymentState(string Value) : IStringEnum<PaymentState>
{
    /// <summary><c>ready</c></summary>
    public static PaymentState Ready { get; } = new("ready");

    /// <summary><c>pending</c></summary>
    public static PaymentState Pending { get; } = new("pending");

    /// <summary><c>settled</c></summary>
    public static PaymentState Settled { get; } = new("settled");

    /// <summary><c>cancelled</c></summary>
    public static PaymentState Cancelled { get; } = new("cancelled");

    /// <summary><c>failed</c></summary>
    public static PaymentState Failed { get; } = new("failed");

    /// <summary><c>refunded</c></summary>
    public static PaymentState Refunded { get; } = new("refunded");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "ready" or "pending" or "settled" or "cancelled" or "failed" or "refunded";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>ready</c></summary>
        public const string Ready = "ready";

        /// <summary><c>pending</c></summary>
        public const string Pending = "pending";

        /// <summary><c>settled</c></summary>
        public const string Settled = "settled";

        /// <summary><c>cancelled</c></summary>
        public const string Cancelled = "cancelled";

        /// <summary><c>failed</c></summary>
        public const string Failed = "failed";

        /// <summary><c>refunded</c></summary>
        public const string Refunded = "refunded";
    }

    static PaymentState IStringEnum<PaymentState>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator PaymentState(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

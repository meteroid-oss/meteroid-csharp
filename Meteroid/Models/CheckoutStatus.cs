// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Where a checkout stands: <c>created</c> waiting for the customer; <c>awaiting_payment</c> paid and being
/// confirmed, or failed and open to a retry; <c>completed</c> paid, its subscription created;
/// <c>expired</c> past its <c>expires_at</c> unpaid; <c>cancelled</c> cancelled before it was paid.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<CheckoutStatus>))]
public readonly partial record struct CheckoutStatus(string Value) : IStringEnum<CheckoutStatus>
{
    /// <summary><c>created</c></summary>
    public static CheckoutStatus Created { get; } = new("created");

    /// <summary><c>awaiting_payment</c></summary>
    public static CheckoutStatus AwaitingPayment { get; } = new("awaiting_payment");

    /// <summary><c>completed</c></summary>
    public static CheckoutStatus Completed { get; } = new("completed");

    /// <summary><c>expired</c></summary>
    public static CheckoutStatus Expired { get; } = new("expired");

    /// <summary><c>cancelled</c></summary>
    public static CheckoutStatus Cancelled { get; } = new("cancelled");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "created" or "awaiting_payment" or "completed" or "expired" or "cancelled";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>created</c></summary>
        public const string Created = "created";

        /// <summary><c>awaiting_payment</c></summary>
        public const string AwaitingPayment = "awaiting_payment";

        /// <summary><c>completed</c></summary>
        public const string Completed = "completed";

        /// <summary><c>expired</c></summary>
        public const string Expired = "expired";

        /// <summary><c>cancelled</c></summary>
        public const string Cancelled = "cancelled";
    }

    static CheckoutStatus IStringEnum<CheckoutStatus>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator CheckoutStatus(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

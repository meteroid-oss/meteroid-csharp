// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Where a delivery is in its retry cycle.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<DeliveryStatus>))]
public readonly partial record struct DeliveryStatus(string Value) : IStringEnum<DeliveryStatus>
{
    /// <summary><c>pending</c></summary>
    public static DeliveryStatus Pending { get; } = new("pending");

    /// <summary><c>in_flight</c></summary>
    public static DeliveryStatus InFlight { get; } = new("in_flight");

    /// <summary><c>succeeded</c></summary>
    public static DeliveryStatus Succeeded { get; } = new("succeeded");

    /// <summary><c>failed</c></summary>
    public static DeliveryStatus Failed { get; } = new("failed");

    /// <summary><c>cancelled</c></summary>
    public static DeliveryStatus Cancelled { get; } = new("cancelled");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "pending" or "in_flight" or "succeeded" or "failed" or "cancelled";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>pending</c></summary>
        public const string Pending = "pending";

        /// <summary><c>in_flight</c></summary>
        public const string InFlight = "in_flight";

        /// <summary><c>succeeded</c></summary>
        public const string Succeeded = "succeeded";

        /// <summary><c>failed</c></summary>
        public const string Failed = "failed";

        /// <summary><c>cancelled</c></summary>
        public const string Cancelled = "cancelled";
    }

    static DeliveryStatus IStringEnum<DeliveryStatus>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator DeliveryStatus(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

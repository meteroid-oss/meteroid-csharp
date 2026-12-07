// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Where the quote is: <c>draft</c> being written; <c>pending</c> sent, waiting for its signatures;
/// <c>accepted</c> signed; <c>declined</c> by the customer; <c>expired</c> unsigned past its expiry;
/// <c>cancelled</c> withdrawn.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<QuoteStatus>))]
public readonly partial record struct QuoteStatus(string Value) : IStringEnum<QuoteStatus>
{
    /// <summary><c>draft</c></summary>
    public static QuoteStatus Draft { get; } = new("draft");

    /// <summary><c>pending</c></summary>
    public static QuoteStatus Pending { get; } = new("pending");

    /// <summary><c>accepted</c></summary>
    public static QuoteStatus Accepted { get; } = new("accepted");

    /// <summary><c>declined</c></summary>
    public static QuoteStatus Declined { get; } = new("declined");

    /// <summary><c>expired</c></summary>
    public static QuoteStatus Expired { get; } = new("expired");

    /// <summary><c>cancelled</c></summary>
    public static QuoteStatus Cancelled { get; } = new("cancelled");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "draft" or "pending" or "accepted" or "declined" or "expired" or "cancelled";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>draft</c></summary>
        public const string Draft = "draft";

        /// <summary><c>pending</c></summary>
        public const string Pending = "pending";

        /// <summary><c>accepted</c></summary>
        public const string Accepted = "accepted";

        /// <summary><c>declined</c></summary>
        public const string Declined = "declined";

        /// <summary><c>expired</c></summary>
        public const string Expired = "expired";

        /// <summary><c>cancelled</c></summary>
        public const string Cancelled = "cancelled";
    }

    static QuoteStatus IStringEnum<QuoteStatus>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator QuoteStatus(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

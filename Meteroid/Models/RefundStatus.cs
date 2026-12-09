// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Where the money of a refund note stands: <c>not_started</c>, no refund was made (the note was
/// issued without <c>refund</c>, or its refund was refused); <c>pending</c>, on its way through the
/// payment provider; <c>succeeded</c>, all of <c>refunded</c> given back; <c>failed</c>, the provider refused
/// it. A provider's webhook moves it from <c>pending</c>; <c>refund.*</c> webhooks follow each step.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<RefundStatus>))]
public readonly partial record struct RefundStatus(string Value) : IStringEnum<RefundStatus>
{
    /// <summary><c>not_started</c></summary>
    public static RefundStatus NotStarted { get; } = new("not_started");

    /// <summary><c>pending</c></summary>
    public static RefundStatus Pending { get; } = new("pending");

    /// <summary><c>succeeded</c></summary>
    public static RefundStatus Succeeded { get; } = new("succeeded");

    /// <summary><c>failed</c></summary>
    public static RefundStatus Failed { get; } = new("failed");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "not_started" or "pending" or "succeeded" or "failed";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>not_started</c></summary>
        public const string NotStarted = "not_started";

        /// <summary><c>pending</c></summary>
        public const string Pending = "pending";

        /// <summary><c>succeeded</c></summary>
        public const string Succeeded = "succeeded";

        /// <summary><c>failed</c></summary>
        public const string Failed = "failed";
    }

    static RefundStatus IStringEnum<RefundStatus>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator RefundStatus(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

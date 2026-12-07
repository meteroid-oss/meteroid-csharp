// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Whether the quote needs an approval before it is sent: <c>not_required</c>, <c>pending</c>,
/// <c>approved</c>, <c>rejected</c>.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<QuoteApproval>))]
public readonly partial record struct QuoteApproval(string Value) : IStringEnum<QuoteApproval>
{
    /// <summary><c>not_required</c></summary>
    public static QuoteApproval NotRequired { get; } = new("not_required");

    /// <summary><c>pending</c></summary>
    public static QuoteApproval Pending { get; } = new("pending");

    /// <summary><c>approved</c></summary>
    public static QuoteApproval Approved { get; } = new("approved");

    /// <summary><c>rejected</c></summary>
    public static QuoteApproval Rejected { get; } = new("rejected");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "not_required" or "pending" or "approved" or "rejected";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>not_required</c></summary>
        public const string NotRequired = "not_required";

        /// <summary><c>pending</c></summary>
        public const string Pending = "pending";

        /// <summary><c>approved</c></summary>
        public const string Approved = "approved";

        /// <summary><c>rejected</c></summary>
        public const string Rejected = "rejected";
    }

    static QuoteApproval IStringEnum<QuoteApproval>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator QuoteApproval(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Why a payment was clawed back. <c>chargeback</c>, <c>debtor_recall</c> (a direct debit recalled) and
/// <c>dispute</c> (lost) leave the invoice paid and mark the payment disputed; any other kind makes
/// the amount due again.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<ReversalKind>))]
public readonly partial record struct ReversalKind(string Value) : IStringEnum<ReversalKind>
{
    /// <summary><c>refund</c></summary>
    public static ReversalKind Refund { get; } = new("refund");

    /// <summary><c>chargeback</c></summary>
    public static ReversalKind Chargeback { get; } = new("chargeback");

    /// <summary><c>debtor_recall</c></summary>
    public static ReversalKind DebtorRecall { get; } = new("debtor_recall");

    /// <summary><c>insufficient_funds</c></summary>
    public static ReversalKind InsufficientFunds { get; } = new("insufficient_funds");

    /// <summary><c>mandate_invalid</c></summary>
    public static ReversalKind MandateInvalid { get; } = new("mandate_invalid");

    /// <summary><c>returned</c></summary>
    public static ReversalKind Returned { get; } = new("returned");

    /// <summary><c>dispute</c></summary>
    public static ReversalKind Dispute { get; } = new("dispute");

    /// <summary><c>other</c></summary>
    public static ReversalKind Other { get; } = new("other");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown =>
        Value
            is "refund"
                or "chargeback"
                or "debtor_recall"
                or "insufficient_funds"
                or "mandate_invalid"
                or "returned"
                or "dispute"
                or "other";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>refund</c></summary>
        public const string Refund = "refund";

        /// <summary><c>chargeback</c></summary>
        public const string Chargeback = "chargeback";

        /// <summary><c>debtor_recall</c></summary>
        public const string DebtorRecall = "debtor_recall";

        /// <summary><c>insufficient_funds</c></summary>
        public const string InsufficientFunds = "insufficient_funds";

        /// <summary><c>mandate_invalid</c></summary>
        public const string MandateInvalid = "mandate_invalid";

        /// <summary><c>returned</c></summary>
        public const string Returned = "returned";

        /// <summary><c>dispute</c></summary>
        public const string Dispute = "dispute";

        /// <summary><c>other</c></summary>
        public const string Other = "other";
    }

    static ReversalKind IStringEnum<ReversalKind>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator ReversalKind(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

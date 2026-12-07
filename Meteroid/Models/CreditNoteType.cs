// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// How the credited amount goes back to the customer: <c>credit_to_balance</c>, to the customer's
/// credit balance, drawn on later invoices; <c>refund</c>, refunded in money; <c>debt_cancellation</c>,
/// what the invoice still owed, cancelled.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<CreditNoteType>))]
public readonly partial record struct CreditNoteType(string Value) : IStringEnum<CreditNoteType>
{
    /// <summary><c>credit_to_balance</c></summary>
    public static CreditNoteType CreditToBalance { get; } = new("credit_to_balance");

    /// <summary><c>refund</c></summary>
    public static CreditNoteType Refund { get; } = new("refund");

    /// <summary><c>debt_cancellation</c></summary>
    public static CreditNoteType DebtCancellation { get; } = new("debt_cancellation");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "credit_to_balance" or "refund" or "debt_cancellation";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>credit_to_balance</c></summary>
        public const string CreditToBalance = "credit_to_balance";

        /// <summary><c>refund</c></summary>
        public const string Refund = "refund";

        /// <summary><c>debt_cancellation</c></summary>
        public const string DebtCancellation = "debt_cancellation";
    }

    static CreditNoteType IStringEnum<CreditNoteType>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator CreditNoteType(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

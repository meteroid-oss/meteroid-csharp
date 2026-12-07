// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What moved the credit. <c>invoice_return</c> is given back by a voided invoice or a credit note;
/// <c>credit_reversal</c> is removed by a credit note, by hand or by a reversed payment;
/// <c>credit_reinstatement</c> is restored once a reversed payment is recovered.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<LedgerEntryType>))]
public readonly partial record struct LedgerEntryType(string Value) : IStringEnum<LedgerEntryType>
{
    /// <summary><c>credit</c></summary>
    public static LedgerEntryType Credit { get; } = new("credit");

    /// <summary><c>invoice_application</c></summary>
    public static LedgerEntryType InvoiceApplication { get; } = new("invoice_application");

    /// <summary><c>invoice_return</c></summary>
    public static LedgerEntryType InvoiceReturn { get; } = new("invoice_return");

    /// <summary><c>credit_reversal</c></summary>
    public static LedgerEntryType CreditReversal { get; } = new("credit_reversal");

    /// <summary><c>credit_reinstatement</c></summary>
    public static LedgerEntryType CreditReinstatement { get; } = new("credit_reinstatement");

    /// <summary><c>credit_expiry</c></summary>
    public static LedgerEntryType CreditExpiry { get; } = new("credit_expiry");

    /// <summary><c>credit_rollover</c></summary>
    public static LedgerEntryType CreditRollover { get; } = new("credit_rollover");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown =>
        Value
            is "credit"
                or "invoice_application"
                or "invoice_return"
                or "credit_reversal"
                or "credit_reinstatement"
                or "credit_expiry"
                or "credit_rollover";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>credit</c></summary>
        public const string Credit = "credit";

        /// <summary><c>invoice_application</c></summary>
        public const string InvoiceApplication = "invoice_application";

        /// <summary><c>invoice_return</c></summary>
        public const string InvoiceReturn = "invoice_return";

        /// <summary><c>credit_reversal</c></summary>
        public const string CreditReversal = "credit_reversal";

        /// <summary><c>credit_reinstatement</c></summary>
        public const string CreditReinstatement = "credit_reinstatement";

        /// <summary><c>credit_expiry</c></summary>
        public const string CreditExpiry = "credit_expiry";

        /// <summary><c>credit_rollover</c></summary>
        public const string CreditRollover = "credit_rollover";
    }

    static LedgerEntryType IStringEnum<LedgerEntryType>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator LedgerEntryType(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

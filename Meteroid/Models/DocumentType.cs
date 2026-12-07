// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What a document a change issues is: <c>invoice</c> the prorated charges, issued when the change
/// applies; <c>credit_note</c> the unused time given back, issued when it applies, its amounts
/// negative; <c>next_invoice</c> the next renewal, under the change.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<DocumentType>))]
public readonly partial record struct DocumentType(string Value) : IStringEnum<DocumentType>
{
    /// <summary><c>invoice</c></summary>
    public static DocumentType Invoice { get; } = new("invoice");

    /// <summary><c>credit_note</c></summary>
    public static DocumentType CreditNote { get; } = new("credit_note");

    /// <summary><c>next_invoice</c></summary>
    public static DocumentType NextInvoice { get; } = new("next_invoice");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "invoice" or "credit_note" or "next_invoice";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>invoice</c></summary>
        public const string Invoice = "invoice";

        /// <summary><c>credit_note</c></summary>
        public const string CreditNote = "credit_note";

        /// <summary><c>next_invoice</c></summary>
        public const string NextInvoice = "next_invoice";
    }

    static DocumentType IStringEnum<DocumentType>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator DocumentType(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

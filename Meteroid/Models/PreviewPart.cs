// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// A part of a preview that could not be priced, left out of it: <c>invoice</c> the invoice the change
/// issues; <c>credit_note</c> the credit note it issues; <c>next_invoice</c> the renewal under it;
/// <c>subscription_after</c> the subscription it leaves, which then reads the new charges on the
/// subscription as it stands, its MRR possibly left out.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<PreviewPart>))]
public readonly partial record struct PreviewPart(string Value) : IStringEnum<PreviewPart>
{
    /// <summary><c>invoice</c></summary>
    public static PreviewPart Invoice { get; } = new("invoice");

    /// <summary><c>credit_note</c></summary>
    public static PreviewPart CreditNote { get; } = new("credit_note");

    /// <summary><c>next_invoice</c></summary>
    public static PreviewPart NextInvoice { get; } = new("next_invoice");

    /// <summary><c>subscription_after</c></summary>
    public static PreviewPart SubscriptionAfter { get; } = new("subscription_after");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "invoice" or "credit_note" or "next_invoice" or "subscription_after";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>invoice</c></summary>
        public const string Invoice = "invoice";

        /// <summary><c>credit_note</c></summary>
        public const string CreditNote = "credit_note";

        /// <summary><c>next_invoice</c></summary>
        public const string NextInvoice = "next_invoice";

        /// <summary><c>subscription_after</c></summary>
        public const string SubscriptionAfter = "subscription_after";
    }

    static PreviewPart IStringEnum<PreviewPart>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator PreviewPart(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

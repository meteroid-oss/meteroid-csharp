// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// An invoice, its amounts in minor units of its currency. Lists carry what the invoice itself
/// holds; <c>lines</c>, <c>payments</c> and <c>credit_notes</c> are read on a single one.
/// </summary>
public sealed partial record Invoice
{
    /// <summary>
    /// <c>total + carried_balance - applied_credits - amount_paid</c>.
    /// </summary>
    [JsonPropertyName("amount_due")]
    public required long AmountDue { get; init; }

    /// <summary>
    /// What payments (and credit notes cancelling its debt) settled of it.
    /// </summary>
    [JsonPropertyName("amount_paid")]
    public required long AmountPaid { get; init; }

    /// <summary>
    /// Paid credit drawn on it, after tax.
    /// </summary>
    [JsonPropertyName("applied_credits")]
    public required long AppliedCredits { get; init; }

    /// <summary>
    /// Whether it is charged automatically to its subscription's payment method, first and on
    /// each retry; <c>false</c>: never, until set back (<c>dunning_status: paused</c> while it is due).
    /// </summary>
    [JsonPropertyName("auto_collection")]
    public required bool AutoCollection { get; init; }

    /// <summary>
    /// Debts carried in from earlier invoices, less a debt it carried to a later one.
    /// </summary>
    [JsonPropertyName("carried_balance")]
    public required long CarriedBalance { get; init; }

    /// <summary>
    /// The consolidated invoice this draft was merged into, which bills it in its place.
    /// </summary>
    [JsonPropertyName("consolidated_into")]
    public InvoiceRef? ConsolidatedInto { get; init; }

    /// <summary>
    /// The invoice reissued in place of this one.
    /// </summary>
    [JsonPropertyName("corrected_by")]
    public InvoiceRef? CorrectedBy { get; init; }

    /// <summary>
    /// The invoice this one corrects (cancelled by a credit note and reissued as this one).
    /// </summary>
    [JsonPropertyName("corrects")]
    public InvoiceRef? Corrects { get; init; }

    /// <summary>
    /// The coupons it applied.
    /// </summary>
    [JsonPropertyName("coupons")]
    public required IReadOnlyList<DocumentCoupon> Coupons { get; init; }

    /// <summary>
    /// When it was created, as a draft or issued at once.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The credit notes issued against it: <c>GET /api/v2/credit-notes/{id}</c>.
    /// </summary>
    [JsonPropertyName("credit_notes")]
    public IReadOnlyList<CreditNoteRef>? CreditNotes { get; init; }

    /// <summary>
    /// ISO 4217: every amount of the invoice is in its minor units.
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    /// <summary>
    /// Values of the tenant's invoice properties, by key.
    /// </summary>
    [JsonPropertyName("custom_properties")]
    public required IReadOnlyDictionary<string, JsonNode> CustomProperties { get; init; }

    /// <summary>
    /// The customer billed.
    /// </summary>
    [JsonPropertyName("customer")]
    public required CustomerRef Customer { get; init; }

    /// <summary>
    /// The customer as the invoice prints it.
    /// </summary>
    [JsonPropertyName("customer_details")]
    public required DocumentCustomer CustomerDetails { get; init; }

    /// <summary>
    /// What coupons and discounts took off, before tax.
    /// </summary>
    [JsonPropertyName("discount")]
    public required long Discount { get; init; }

    /// <summary>
    /// When it is due: <c>invoice_date</c> plus <c>net_terms</c>, unless set by hand; absent on a draft
    /// whose due date is computed when it is issued.
    /// </summary>
    [JsonPropertyName("due_date")]
    public DateOnly? DueDate { get; init; }

    /// <summary>
    /// Where the automatic charge's retries stand; read on a single invoice, absent from lists
    /// and outside dunning (no automatic charge failed and none is paused, or nothing is due).
    /// </summary>
    [JsonPropertyName("dunning_status")]
    public DunningStatus? DunningStatus { get; init; }

    /// <summary>
    /// Whether the structured e-invoice was produced; none when e-invoicing was off.
    /// </summary>
    [JsonPropertyName("einvoicing_status")]
    public EInvoicingStatus? EinvoicingStatus { get; init; }

    /// <summary>
    /// Which of its files (PDF, e-invoice XML) are ready to download.
    /// </summary>
    [JsonPropertyName("files")]
    public required DocumentFiles Files { get; init; }

    /// <summary>
    /// When it was issued.
    /// </summary>
    [JsonPropertyName("finalized_at")]
    public DateTimeOffset? FinalizedAt { get; init; }

    /// <summary>
    /// The invoice's id, <c>inv_…</c>.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    /// When it is issued; a draft's, the date finalizing it today would stamp.
    /// </summary>
    [JsonPropertyName("invoice_date")]
    public required DateOnly InvoiceDate { get; init; }

    /// <summary>
    /// Its lines, as issued; read on a single invoice, absent from lists.
    /// </summary>
    [JsonPropertyName("lines")]
    public IReadOnlyList<DocumentLine>? Lines { get; init; }

    /// <summary>
    /// When it was written off.
    /// </summary>
    [JsonPropertyName("marked_uncollectible_at")]
    public DateTimeOffset? MarkedUncollectibleAt { get; init; }

    /// <summary>
    /// A note printed on the invoice.
    /// </summary>
    [JsonPropertyName("memo")]
    public string? Memo { get; init; }

    /// <summary>
    /// Days it is due after it is issued.
    /// </summary>
    [JsonPropertyName("net_terms")]
    public required int NetTerms { get; init; }

    /// <summary>
    /// When the automatic charge is retried next, as the dunning policy plans it; absent once
    /// none is planned.
    /// </summary>
    [JsonPropertyName("next_payment_attempt_at")]
    public DateTimeOffset? NextPaymentAttemptAt { get; init; }

    /// <summary>
    /// Its number as printed, from the invoicing entity's sequence when it is finalized; absent
    /// until then, and on an invoice closed or voided without being finalized.
    /// </summary>
    [JsonPropertyName("number")]
    public string? Number { get; init; }

    /// <summary>
    /// When it was paid in full.
    /// </summary>
    [JsonPropertyName("paid_at")]
    public DateTimeOffset? PaidAt { get; init; }

    /// <summary>
    /// The automatic charges that failed so far (the customer's own attempts are not counted);
    /// read on a single invoice, absent from lists.
    /// </summary>
    [JsonPropertyName("payment_attempt_count")]
    public int? PaymentAttemptCount { get; init; }

    /// <summary>
    /// What is paid of it.
    /// </summary>
    [JsonPropertyName("payment_status")]
    public required PaymentStatus PaymentStatus { get; init; }

    /// <summary>
    /// Its payments and refunds, by when they were processed (those not processed yet first).
    /// </summary>
    [JsonPropertyName("payments")]
    public IReadOnlyList<InvoicePayment>? Payments { get; init; }

    /// <summary>
    /// The day after the last its lines bill, exclusive (<c>[period_start, period_end)</c>); absent on
    /// an invoice of no period. Dates are UTC days.
    /// </summary>
    [JsonPropertyName("period_end")]
    public DateOnly? PeriodEnd { get; init; }

    /// <summary>
    /// The first day its lines bill (a renewal billing usage in arrears starts on the period it
    /// closes), or its own date for an invoice of no period.
    /// </summary>
    [JsonPropertyName("period_start")]
    public required DateOnly PeriodStart { get; init; }

    /// <summary>
    /// Promotional credit taken off before tax.
    /// </summary>
    [JsonPropertyName("promotional_credits")]
    public required long PromotionalCredits { get; init; }

    /// <summary>
    /// The customer's purchase order number, printed on the invoice.
    /// </summary>
    [JsonPropertyName("purchase_order")]
    public string? PurchaseOrder { get; init; }

    /// <summary>
    /// The payment reference a transfer quotes: the number's letters and digits, set when it is
    /// finalized.
    /// </summary>
    [JsonPropertyName("reference")]
    public string? Reference { get; init; }

    /// <summary>
    /// Where it is in its life.
    /// </summary>
    [JsonPropertyName("status")]
    public required InvoiceStatus Status { get; init; }

    /// <summary>
    /// The subscription it bills; absent on a one-off invoice.
    /// </summary>
    [JsonPropertyName("subscription")]
    public SubscriptionRef? Subscription { get; init; }

    /// <summary>
    /// Before discounts, credit and tax.
    /// </summary>
    [JsonPropertyName("subtotal")]
    public required long Subtotal { get; init; }

    /// <summary>
    /// The tax, the sum of <c>taxes</c>.
    /// </summary>
    [JsonPropertyName("tax")]
    public required long Tax { get; init; }

    /// <summary>
    /// Its prices were quoted tax included. Amounts are net all the same: the tax was carved out.
    /// </summary>
    [JsonPropertyName("tax_inclusive")]
    public required bool TaxInclusive { get; init; }

    /// <summary>
    /// Its tax, one entry per rate.
    /// </summary>
    [JsonPropertyName("taxes")]
    public required IReadOnlyList<DocumentTax> Taxes { get; init; }

    /// <summary>
    /// <c>subtotal - discount - promotional_credits + tax</c>.
    /// </summary>
    [JsonPropertyName("total")]
    public required long Total { get; init; }

    /// <summary>
    /// Why it was issued.
    /// </summary>
    [JsonPropertyName("type")]
    public required InvoiceType Type { get; init; }

    /// <summary>
    /// When it last changed: any edit of a draft (its lines, its customer's details, its annexes),
    /// its issue, its payment, its custom properties. What <c>updated_after</c> filters on.
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// When it was voided.
    /// </summary>
    [JsonPropertyName("voided_at")]
    public DateTimeOffset? VoidedAt { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(Invoice? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AmountDue, other.AmountDue)
        && global::Meteroid.Equality.Equal(AmountPaid, other.AmountPaid)
        && global::Meteroid.Equality.Equal(AppliedCredits, other.AppliedCredits)
        && global::Meteroid.Equality.Equal(AutoCollection, other.AutoCollection)
        && global::Meteroid.Equality.Equal(CarriedBalance, other.CarriedBalance)
        && global::Meteroid.Equality.Equal(ConsolidatedInto, other.ConsolidatedInto)
        && global::Meteroid.Equality.Equal(CorrectedBy, other.CorrectedBy)
        && global::Meteroid.Equality.Equal(Corrects, other.Corrects)
        && global::Meteroid.Equality.Equal(Coupons, other.Coupons)
        && global::Meteroid.Equality.Equal(CreatedAt, other.CreatedAt)
        && global::Meteroid.Equality.Equal(CreditNotes, other.CreditNotes)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(CustomProperties, other.CustomProperties)
        && global::Meteroid.Equality.Equal(Customer, other.Customer)
        && global::Meteroid.Equality.Equal(CustomerDetails, other.CustomerDetails)
        && global::Meteroid.Equality.Equal(Discount, other.Discount)
        && global::Meteroid.Equality.Equal(DueDate, other.DueDate)
        && global::Meteroid.Equality.Equal(DunningStatus, other.DunningStatus)
        && global::Meteroid.Equality.Equal(EinvoicingStatus, other.EinvoicingStatus)
        && global::Meteroid.Equality.Equal(Files, other.Files)
        && global::Meteroid.Equality.Equal(FinalizedAt, other.FinalizedAt)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(InvoiceDate, other.InvoiceDate)
        && global::Meteroid.Equality.Equal(Lines, other.Lines)
        && global::Meteroid.Equality.Equal(MarkedUncollectibleAt, other.MarkedUncollectibleAt)
        && global::Meteroid.Equality.Equal(Memo, other.Memo)
        && global::Meteroid.Equality.Equal(NetTerms, other.NetTerms)
        && global::Meteroid.Equality.Equal(NextPaymentAttemptAt, other.NextPaymentAttemptAt)
        && global::Meteroid.Equality.Equal(Number, other.Number)
        && global::Meteroid.Equality.Equal(PaidAt, other.PaidAt)
        && global::Meteroid.Equality.Equal(PaymentAttemptCount, other.PaymentAttemptCount)
        && global::Meteroid.Equality.Equal(PaymentStatus, other.PaymentStatus)
        && global::Meteroid.Equality.Equal(Payments, other.Payments)
        && global::Meteroid.Equality.Equal(PeriodEnd, other.PeriodEnd)
        && global::Meteroid.Equality.Equal(PeriodStart, other.PeriodStart)
        && global::Meteroid.Equality.Equal(PromotionalCredits, other.PromotionalCredits)
        && global::Meteroid.Equality.Equal(PurchaseOrder, other.PurchaseOrder)
        && global::Meteroid.Equality.Equal(Reference, other.Reference)
        && global::Meteroid.Equality.Equal(Status, other.Status)
        && global::Meteroid.Equality.Equal(Subscription, other.Subscription)
        && global::Meteroid.Equality.Equal(Subtotal, other.Subtotal)
        && global::Meteroid.Equality.Equal(Tax, other.Tax)
        && global::Meteroid.Equality.Equal(TaxInclusive, other.TaxInclusive)
        && global::Meteroid.Equality.Equal(Taxes, other.Taxes)
        && global::Meteroid.Equality.Equal(Total, other.Total)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(UpdatedAt, other.UpdatedAt)
        && global::Meteroid.Equality.Equal(VoidedAt, other.VoidedAt)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AmountDue));
        hash.Add(global::Meteroid.Equality.Hash(AmountPaid));
        hash.Add(global::Meteroid.Equality.Hash(AppliedCredits));
        hash.Add(global::Meteroid.Equality.Hash(AutoCollection));
        hash.Add(global::Meteroid.Equality.Hash(CarriedBalance));
        hash.Add(global::Meteroid.Equality.Hash(ConsolidatedInto));
        hash.Add(global::Meteroid.Equality.Hash(CorrectedBy));
        hash.Add(global::Meteroid.Equality.Hash(Corrects));
        hash.Add(global::Meteroid.Equality.Hash(Coupons));
        hash.Add(global::Meteroid.Equality.Hash(CreatedAt));
        hash.Add(global::Meteroid.Equality.Hash(CreditNotes));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(CustomProperties));
        hash.Add(global::Meteroid.Equality.Hash(Customer));
        hash.Add(global::Meteroid.Equality.Hash(CustomerDetails));
        hash.Add(global::Meteroid.Equality.Hash(Discount));
        hash.Add(global::Meteroid.Equality.Hash(DueDate));
        hash.Add(global::Meteroid.Equality.Hash(DunningStatus));
        hash.Add(global::Meteroid.Equality.Hash(EinvoicingStatus));
        hash.Add(global::Meteroid.Equality.Hash(Files));
        hash.Add(global::Meteroid.Equality.Hash(FinalizedAt));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(InvoiceDate));
        hash.Add(global::Meteroid.Equality.Hash(Lines));
        hash.Add(global::Meteroid.Equality.Hash(MarkedUncollectibleAt));
        hash.Add(global::Meteroid.Equality.Hash(Memo));
        hash.Add(global::Meteroid.Equality.Hash(NetTerms));
        hash.Add(global::Meteroid.Equality.Hash(NextPaymentAttemptAt));
        hash.Add(global::Meteroid.Equality.Hash(Number));
        hash.Add(global::Meteroid.Equality.Hash(PaidAt));
        hash.Add(global::Meteroid.Equality.Hash(PaymentAttemptCount));
        hash.Add(global::Meteroid.Equality.Hash(PaymentStatus));
        hash.Add(global::Meteroid.Equality.Hash(Payments));
        hash.Add(global::Meteroid.Equality.Hash(PeriodEnd));
        hash.Add(global::Meteroid.Equality.Hash(PeriodStart));
        hash.Add(global::Meteroid.Equality.Hash(PromotionalCredits));
        hash.Add(global::Meteroid.Equality.Hash(PurchaseOrder));
        hash.Add(global::Meteroid.Equality.Hash(Reference));
        hash.Add(global::Meteroid.Equality.Hash(Status));
        hash.Add(global::Meteroid.Equality.Hash(Subscription));
        hash.Add(global::Meteroid.Equality.Hash(Subtotal));
        hash.Add(global::Meteroid.Equality.Hash(Tax));
        hash.Add(global::Meteroid.Equality.Hash(TaxInclusive));
        hash.Add(global::Meteroid.Equality.Hash(Taxes));
        hash.Add(global::Meteroid.Equality.Hash(Total));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(UpdatedAt));
        hash.Add(global::Meteroid.Equality.Hash(VoidedAt));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

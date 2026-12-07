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
/// A subscription's next invoice as it would be issued today: its fixed charges for the next
/// period, the usage of the current one so far, the changes scheduled by its date, and the credit
/// it would draw once every invoice billed before it drew its own. Amounts in minor units.
/// </summary>
public sealed partial record UpcomingInvoice
{
    /// <summary>
    /// What is left to pay once credit applies.
    /// </summary>
    [JsonPropertyName("amount_due")]
    public required long AmountDue { get; init; }

    /// <summary>
    /// Credit drawn on the taxed total.
    /// </summary>
    [JsonPropertyName("applied_credits")]
    public required long AppliedCredits { get; init; }

    /// <summary>
    /// The pending invoices billed first that draw on the same credit.
    /// </summary>
    [JsonPropertyName("billed_first")]
    public IReadOnlyList<BilledFirst>? BilledFirst { get; init; }

    /// <summary>
    /// What it settles besides a renewal; absent for a plain renewal.
    /// </summary>
    [JsonPropertyName("change")]
    public UpcomingInvoiceChange? Change { get; init; }

    /// <summary>The <c>coupons</c> property.</summary>
    [JsonPropertyName("coupons")]
    public IReadOnlyList<DocumentCoupon>? Coupons { get; init; }

    /// <summary>
    /// The credit is shared with other pending invoices, so the amounts after it are estimates.
    /// </summary>
    [JsonPropertyName("credit_estimate_shared")]
    public required bool CreditEstimateShared { get; init; }

    /// <summary>
    /// The credit drawn, by kind, in draw order.
    /// </summary>
    [JsonPropertyName("credits")]
    public required IReadOnlyList<UpcomingCredit> Credits { get; init; }

    /// <summary>
    /// ISO 4217.
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    /// <summary>
    /// What discounts and coupons take off.
    /// </summary>
    [JsonPropertyName("discount")]
    public required long Discount { get; init; }

    /// <summary>
    /// <c>finalized_on</c> plus <c>net_terms</c>.
    /// </summary>
    [JsonPropertyName("due_date")]
    public required DateOnly DueDate { get; init; }

    /// <summary>
    /// When it is finalized, issued and dated (and charged, when charged automatically):
    /// <c>invoice_date</c> plus the invoicing entity's grace period (24 hours unless set otherwise),
    /// which leaves time for late usage events.
    /// </summary>
    [JsonPropertyName("finalized_on")]
    public required DateOnly FinalizedOn { get; init; }

    /// <summary>
    /// The boundary it bills at: the current period's end, or the end date of a final invoice
    /// (<c>change: ends</c>). The invoice is issued, and dated, on <c>finalized_on</c>.
    /// </summary>
    [JsonPropertyName("invoice_date")]
    public required DateOnly InvoiceDate { get; init; }

    /// <summary>
    /// False when nothing will be invoiced: a subscription that never activated ends without one.
    /// </summary>
    [JsonPropertyName("invoiced")]
    public required bool Invoiced { get; init; }

    /// <summary>The <c>lines</c> property.</summary>
    [JsonPropertyName("lines")]
    public required IReadOnlyList<DocumentLine> Lines { get; init; }

    /// <summary>The <c>net_terms</c> property.</summary>
    [JsonPropertyName("net_terms")]
    public required int NetTerms { get; init; }

    /// <summary>
    /// The plan a scheduled plan change moves to.
    /// </summary>
    [JsonPropertyName("new_plan")]
    public PlanRef? NewPlan { get; init; }

    /// <summary>
    /// The day after the last its lines bill, exclusive.
    /// </summary>
    [JsonPropertyName("period_end")]
    public required DateOnly PeriodEnd { get; init; }

    /// <summary>
    /// The first day its lines bill, as on the invoice it becomes: a fee billed in advance bills
    /// the next period, usage the current one. The current period's start when it bills no days.
    /// </summary>
    [JsonPropertyName("period_start")]
    public required DateOnly PeriodStart { get; init; }

    /// <summary>
    /// The plan the subscription is on now.
    /// </summary>
    [JsonPropertyName("plan")]
    public required PlanRef Plan { get; init; }

    /// <summary>
    /// Promotional credit drawn before tax.
    /// </summary>
    [JsonPropertyName("promotional_credits")]
    public required long PromotionalCredits { get; init; }

    /// <summary>The <c>subscription</c> property.</summary>
    [JsonPropertyName("subscription")]
    public required SubscriptionRef Subscription { get; init; }

    /// <summary>
    /// The lines' total before discounts, credit and tax.
    /// </summary>
    [JsonPropertyName("subtotal")]
    public required long Subtotal { get; init; }

    /// <summary>The <c>tax</c> property.</summary>
    [JsonPropertyName("tax")]
    public required long Tax { get; init; }

    /// <summary>The <c>taxes</c> property.</summary>
    [JsonPropertyName("taxes")]
    public IReadOnlyList<DocumentTax>? Taxes { get; init; }

    /// <summary>
    /// The total, tax included.
    /// </summary>
    [JsonPropertyName("total")]
    public required long Total { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(UpcomingInvoice? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AmountDue, other.AmountDue)
        && global::Meteroid.Equality.Equal(AppliedCredits, other.AppliedCredits)
        && global::Meteroid.Equality.Equal(BilledFirst, other.BilledFirst)
        && global::Meteroid.Equality.Equal(Change, other.Change)
        && global::Meteroid.Equality.Equal(Coupons, other.Coupons)
        && global::Meteroid.Equality.Equal(CreditEstimateShared, other.CreditEstimateShared)
        && global::Meteroid.Equality.Equal(Credits, other.Credits)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(Discount, other.Discount)
        && global::Meteroid.Equality.Equal(DueDate, other.DueDate)
        && global::Meteroid.Equality.Equal(FinalizedOn, other.FinalizedOn)
        && global::Meteroid.Equality.Equal(InvoiceDate, other.InvoiceDate)
        && global::Meteroid.Equality.Equal(Invoiced, other.Invoiced)
        && global::Meteroid.Equality.Equal(Lines, other.Lines)
        && global::Meteroid.Equality.Equal(NetTerms, other.NetTerms)
        && global::Meteroid.Equality.Equal(NewPlan, other.NewPlan)
        && global::Meteroid.Equality.Equal(PeriodEnd, other.PeriodEnd)
        && global::Meteroid.Equality.Equal(PeriodStart, other.PeriodStart)
        && global::Meteroid.Equality.Equal(Plan, other.Plan)
        && global::Meteroid.Equality.Equal(PromotionalCredits, other.PromotionalCredits)
        && global::Meteroid.Equality.Equal(Subscription, other.Subscription)
        && global::Meteroid.Equality.Equal(Subtotal, other.Subtotal)
        && global::Meteroid.Equality.Equal(Tax, other.Tax)
        && global::Meteroid.Equality.Equal(Taxes, other.Taxes)
        && global::Meteroid.Equality.Equal(Total, other.Total)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AmountDue));
        hash.Add(global::Meteroid.Equality.Hash(AppliedCredits));
        hash.Add(global::Meteroid.Equality.Hash(BilledFirst));
        hash.Add(global::Meteroid.Equality.Hash(Change));
        hash.Add(global::Meteroid.Equality.Hash(Coupons));
        hash.Add(global::Meteroid.Equality.Hash(CreditEstimateShared));
        hash.Add(global::Meteroid.Equality.Hash(Credits));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(Discount));
        hash.Add(global::Meteroid.Equality.Hash(DueDate));
        hash.Add(global::Meteroid.Equality.Hash(FinalizedOn));
        hash.Add(global::Meteroid.Equality.Hash(InvoiceDate));
        hash.Add(global::Meteroid.Equality.Hash(Invoiced));
        hash.Add(global::Meteroid.Equality.Hash(Lines));
        hash.Add(global::Meteroid.Equality.Hash(NetTerms));
        hash.Add(global::Meteroid.Equality.Hash(NewPlan));
        hash.Add(global::Meteroid.Equality.Hash(PeriodEnd));
        hash.Add(global::Meteroid.Equality.Hash(PeriodStart));
        hash.Add(global::Meteroid.Equality.Hash(Plan));
        hash.Add(global::Meteroid.Equality.Hash(PromotionalCredits));
        hash.Add(global::Meteroid.Equality.Hash(Subscription));
        hash.Add(global::Meteroid.Equality.Hash(Subtotal));
        hash.Add(global::Meteroid.Equality.Hash(Tax));
        hash.Add(global::Meteroid.Equality.Hash(Taxes));
        hash.Add(global::Meteroid.Equality.Hash(Total));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

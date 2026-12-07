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
/// A quote. Lists carry what the quote itself holds; <c>charges</c>, <c>add_ons</c>, <c>coupons</c>,
/// <c>minimum</c>, <c>phases</c>, <c>term</c>, <c>signatures</c> and <c>totals</c> are read on a single one.
/// </summary>
public sealed partial record Quote
{
    /// <summary>The <c>accepted_at</c> property.</summary>
    [JsonPropertyName("accepted_at")]
    public DateTimeOffset? AcceptedAt { get; init; }

    /// <summary>The <c>activation</c> property.</summary>
    [JsonPropertyName("activation")]
    public required Activation Activation { get; init; }

    /// <summary>The <c>add_ons</c> property.</summary>
    [JsonPropertyName("add_ons")]
    public IReadOnlyList<QuotedAddOn>? AddOns { get; init; }

    /// <summary>The <c>approval</c> property.</summary>
    [JsonPropertyName("approval")]
    public required QuoteApproval Approval { get; init; }

    /// <summary>The <c>billing_day_anchor</c> property.</summary>
    [JsonPropertyName("billing_day_anchor")]
    public int? BillingDayAnchor { get; init; }

    /// <summary>The <c>charges</c> property.</summary>
    [JsonPropertyName("charges")]
    public IReadOnlyList<QuoteCharge>? Charges { get; init; }

    /// <summary>The <c>conversion_error</c> property.</summary>
    [JsonPropertyName("conversion_error")]
    public ConversionError? ConversionError { get; init; }

    /// <summary>The <c>converted_at</c> property.</summary>
    [JsonPropertyName("converted_at")]
    public DateTimeOffset? ConvertedAt { get; init; }

    /// <summary>The <c>coupons</c> property.</summary>
    [JsonPropertyName("coupons")]
    public IReadOnlyList<CouponRef>? Coupons { get; init; }

    /// <summary>
    /// Accepted, it converts into its subscription at once.
    /// </summary>
    [JsonPropertyName("create_subscription_on_acceptance")]
    public required bool CreateSubscriptionOnAcceptance { get; init; }

    /// <summary>The <c>created_at</c> property.</summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>The <c>currency</c> property.</summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    /// <summary>
    /// Values of the tenant's quote properties, by key.
    /// </summary>
    [JsonPropertyName("custom_properties")]
    public required IReadOnlyDictionary<string, JsonNode> CustomProperties { get; init; }

    /// <summary>The <c>customer</c> property.</summary>
    [JsonPropertyName("customer")]
    public required CustomerRef Customer { get; init; }

    /// <summary>The <c>customer_actions</c> property.</summary>
    [JsonPropertyName("customer_actions")]
    public required CustomerActions CustomerActions { get; init; }

    /// <summary>The <c>decline_reason</c> property.</summary>
    [JsonPropertyName("decline_reason")]
    public string? DeclineReason { get; init; }

    /// <summary>The <c>declined_at</c> property.</summary>
    [JsonPropertyName("declined_at")]
    public DateTimeOffset? DeclinedAt { get; init; }

    /// <summary>The <c>end_date</c> property.</summary>
    [JsonPropertyName("end_date")]
    public DateOnly? EndDate { get; init; }

    /// <summary>The <c>expires_at</c> property.</summary>
    [JsonPropertyName("expires_at")]
    public DateTimeOffset? ExpiresAt { get; init; }

    /// <summary>The <c>hubspot_deal_id</c> property.</summary>
    [JsonPropertyName("hubspot_deal_id")]
    public string? HubspotDealId { get; init; }

    /// <summary>
    /// The quote's id, <c>quo_…</c>.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    /// Never shown to the customer.
    /// </summary>
    [JsonPropertyName("internal_notes")]
    public string? InternalNotes { get; init; }

    /// <summary>The <c>invoicing</c> property.</summary>
    [JsonPropertyName("invoicing")]
    public required QuoteInvoicing Invoicing { get; init; }

    /// <summary>
    /// The level of each usage-levels charge, by product code, as the usage it includes:
    /// <c>{"api": "10000"}</c>.
    /// </summary>
    [JsonPropertyName("levels")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public IReadOnlyDictionary<string, decimal>? Levels { get; init; }

    /// <summary>The <c>minimum</c> property.</summary>
    [JsonPropertyName("minimum")]
    public Minimum? Minimum { get; init; }

    /// <summary>The <c>number</c> property.</summary>
    [JsonPropertyName("number")]
    public required string Number { get; init; }

    /// <summary>
    /// The offer it states, as written: its plan's start offer (<c>plan</c>), <c>none</c>, or a catalog
    /// offer. Read on a single one.
    /// </summary>
    [JsonPropertyName("offer")]
    public SubscriptionOfferInput? Offer { get; init; }

    /// <summary>
    /// What its offer gives the subscription: frozen when the quote is sent, else as the offer
    /// stands. Absent when it states none; read on a single one.
    /// </summary>
    [JsonPropertyName("offer_grants")]
    public QuoteOfferGrants? OfferGrants { get; init; }

    /// <summary>
    /// Markdown before the pricing.
    /// </summary>
    [JsonPropertyName("overview")]
    public string? Overview { get; init; }

    /// <summary>
    /// How its subscription's invoices are paid; absent: as its invoicing entity offers.
    /// </summary>
    [JsonPropertyName("payment_methods")]
    public PaymentMethods? PaymentMethods { get; init; }

    /// <summary>
    /// Its price schedule.
    /// </summary>
    [JsonPropertyName("phases")]
    public IReadOnlyList<QuotePhase>? Phases { get; init; }

    /// <summary>
    /// The plan, with the version and option it sells.
    /// </summary>
    [JsonPropertyName("plan")]
    public required PlanRef Plan { get; init; }

    /// <summary>
    /// The starting count of each managed quantity its seat charges count, by code:
    /// <c>{"users": "12"}</c>.
    /// </summary>
    [JsonPropertyName("quantities")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public IReadOnlyDictionary<string, decimal>? Quantities { get; init; }

    /// <summary>The <c>sections</c> property.</summary>
    [JsonPropertyName("sections")]
    public required IReadOnlyList<QuoteSection> Sections { get; init; }

    /// <summary>The <c>sent_at</c> property.</summary>
    [JsonPropertyName("sent_at")]
    public DateTimeOffset? SentAt { get; init; }

    /// <summary>The <c>signatures</c> property.</summary>
    [JsonPropertyName("signatures")]
    public IReadOnlyList<QuoteSignature>? Signatures { get; init; }

    /// <summary>The <c>signers</c> property.</summary>
    [JsonPropertyName("signers")]
    public required QuoteSigners Signers { get; init; }

    /// <summary>
    /// The day its subscription starts; the acceptance's when absent.
    /// </summary>
    [JsonPropertyName("start_date")]
    public DateOnly? StartDate { get; init; }

    /// <summary>The <c>status</c> property.</summary>
    [JsonPropertyName("status")]
    public required QuoteStatus Status { get; init; }

    /// <summary>
    /// The subscription it converted to.
    /// </summary>
    [JsonPropertyName("subscription")]
    public SubscriptionRef? Subscription { get; init; }

    /// <summary>The <c>term</c> property.</summary>
    [JsonPropertyName("term")]
    public QuoteTerm? Term { get; init; }

    /// <summary>
    /// Markdown after the pricing.
    /// </summary>
    [JsonPropertyName("terms")]
    public string? Terms { get; init; }

    /// <summary>The <c>totals</c> property.</summary>
    [JsonPropertyName("totals")]
    public QuoteTotals? Totals { get; init; }

    /// <summary>The <c>trial</c> property.</summary>
    [JsonPropertyName("trial")]
    public QuoteTrial? Trial { get; init; }

    /// <summary>The <c>updated_at</c> property.</summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The volume agreement its subscription joins; read on a single one.
    /// </summary>
    [JsonPropertyName("volume_agreement")]
    public VolumeAgreementRef? VolumeAgreement { get; init; }

    /// <summary>
    /// What its subscription would be accepted with, as created or replaced:
    /// <c>plan_sold_for_mismatch</c>, <c>metric_not_attributed</c>.
    /// </summary>
    [JsonPropertyName("warnings")]
    public IReadOnlyList<string>? Warnings { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(Quote? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AcceptedAt, other.AcceptedAt)
        && global::Meteroid.Equality.Equal(Activation, other.Activation)
        && global::Meteroid.Equality.Equal(AddOns, other.AddOns)
        && global::Meteroid.Equality.Equal(Approval, other.Approval)
        && global::Meteroid.Equality.Equal(BillingDayAnchor, other.BillingDayAnchor)
        && global::Meteroid.Equality.Equal(Charges, other.Charges)
        && global::Meteroid.Equality.Equal(ConversionError, other.ConversionError)
        && global::Meteroid.Equality.Equal(ConvertedAt, other.ConvertedAt)
        && global::Meteroid.Equality.Equal(Coupons, other.Coupons)
        && global::Meteroid.Equality.Equal(CreateSubscriptionOnAcceptance, other.CreateSubscriptionOnAcceptance)
        && global::Meteroid.Equality.Equal(CreatedAt, other.CreatedAt)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(CustomProperties, other.CustomProperties)
        && global::Meteroid.Equality.Equal(Customer, other.Customer)
        && global::Meteroid.Equality.Equal(CustomerActions, other.CustomerActions)
        && global::Meteroid.Equality.Equal(DeclineReason, other.DeclineReason)
        && global::Meteroid.Equality.Equal(DeclinedAt, other.DeclinedAt)
        && global::Meteroid.Equality.Equal(EndDate, other.EndDate)
        && global::Meteroid.Equality.Equal(ExpiresAt, other.ExpiresAt)
        && global::Meteroid.Equality.Equal(HubspotDealId, other.HubspotDealId)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(InternalNotes, other.InternalNotes)
        && global::Meteroid.Equality.Equal(Invoicing, other.Invoicing)
        && global::Meteroid.Equality.Equal(Levels, other.Levels)
        && global::Meteroid.Equality.Equal(Minimum, other.Minimum)
        && global::Meteroid.Equality.Equal(Number, other.Number)
        && global::Meteroid.Equality.Equal(Offer, other.Offer)
        && global::Meteroid.Equality.Equal(OfferGrants, other.OfferGrants)
        && global::Meteroid.Equality.Equal(Overview, other.Overview)
        && global::Meteroid.Equality.Equal(PaymentMethods, other.PaymentMethods)
        && global::Meteroid.Equality.Equal(Phases, other.Phases)
        && global::Meteroid.Equality.Equal(Plan, other.Plan)
        && global::Meteroid.Equality.Equal(Quantities, other.Quantities)
        && global::Meteroid.Equality.Equal(Sections, other.Sections)
        && global::Meteroid.Equality.Equal(SentAt, other.SentAt)
        && global::Meteroid.Equality.Equal(Signatures, other.Signatures)
        && global::Meteroid.Equality.Equal(Signers, other.Signers)
        && global::Meteroid.Equality.Equal(StartDate, other.StartDate)
        && global::Meteroid.Equality.Equal(Status, other.Status)
        && global::Meteroid.Equality.Equal(Subscription, other.Subscription)
        && global::Meteroid.Equality.Equal(Term, other.Term)
        && global::Meteroid.Equality.Equal(Terms, other.Terms)
        && global::Meteroid.Equality.Equal(Totals, other.Totals)
        && global::Meteroid.Equality.Equal(Trial, other.Trial)
        && global::Meteroid.Equality.Equal(UpdatedAt, other.UpdatedAt)
        && global::Meteroid.Equality.Equal(VolumeAgreement, other.VolumeAgreement)
        && global::Meteroid.Equality.Equal(Warnings, other.Warnings)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AcceptedAt));
        hash.Add(global::Meteroid.Equality.Hash(Activation));
        hash.Add(global::Meteroid.Equality.Hash(AddOns));
        hash.Add(global::Meteroid.Equality.Hash(Approval));
        hash.Add(global::Meteroid.Equality.Hash(BillingDayAnchor));
        hash.Add(global::Meteroid.Equality.Hash(Charges));
        hash.Add(global::Meteroid.Equality.Hash(ConversionError));
        hash.Add(global::Meteroid.Equality.Hash(ConvertedAt));
        hash.Add(global::Meteroid.Equality.Hash(Coupons));
        hash.Add(global::Meteroid.Equality.Hash(CreateSubscriptionOnAcceptance));
        hash.Add(global::Meteroid.Equality.Hash(CreatedAt));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(CustomProperties));
        hash.Add(global::Meteroid.Equality.Hash(Customer));
        hash.Add(global::Meteroid.Equality.Hash(CustomerActions));
        hash.Add(global::Meteroid.Equality.Hash(DeclineReason));
        hash.Add(global::Meteroid.Equality.Hash(DeclinedAt));
        hash.Add(global::Meteroid.Equality.Hash(EndDate));
        hash.Add(global::Meteroid.Equality.Hash(ExpiresAt));
        hash.Add(global::Meteroid.Equality.Hash(HubspotDealId));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(InternalNotes));
        hash.Add(global::Meteroid.Equality.Hash(Invoicing));
        hash.Add(global::Meteroid.Equality.Hash(Levels));
        hash.Add(global::Meteroid.Equality.Hash(Minimum));
        hash.Add(global::Meteroid.Equality.Hash(Number));
        hash.Add(global::Meteroid.Equality.Hash(Offer));
        hash.Add(global::Meteroid.Equality.Hash(OfferGrants));
        hash.Add(global::Meteroid.Equality.Hash(Overview));
        hash.Add(global::Meteroid.Equality.Hash(PaymentMethods));
        hash.Add(global::Meteroid.Equality.Hash(Phases));
        hash.Add(global::Meteroid.Equality.Hash(Plan));
        hash.Add(global::Meteroid.Equality.Hash(Quantities));
        hash.Add(global::Meteroid.Equality.Hash(Sections));
        hash.Add(global::Meteroid.Equality.Hash(SentAt));
        hash.Add(global::Meteroid.Equality.Hash(Signatures));
        hash.Add(global::Meteroid.Equality.Hash(Signers));
        hash.Add(global::Meteroid.Equality.Hash(StartDate));
        hash.Add(global::Meteroid.Equality.Hash(Status));
        hash.Add(global::Meteroid.Equality.Hash(Subscription));
        hash.Add(global::Meteroid.Equality.Hash(Term));
        hash.Add(global::Meteroid.Equality.Hash(Terms));
        hash.Add(global::Meteroid.Equality.Hash(Totals));
        hash.Add(global::Meteroid.Equality.Hash(Trial));
        hash.Add(global::Meteroid.Equality.Hash(UpdatedAt));
        hash.Add(global::Meteroid.Equality.Hash(VolumeAgreement));
        hash.Add(global::Meteroid.Equality.Hash(Warnings));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

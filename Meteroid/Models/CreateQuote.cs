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
/// A quote written whole: on create, and to replace a draft or a pending quote nobody signed.
/// What it sells is named as <c>POST /subscriptions</c> names it.
/// </summary>
public sealed partial record CreateQuote
{
    /// <summary>The <c>activation</c> property.</summary>
    [JsonPropertyName("activation")]
    public Activation? Activation { get; init; }

    /// <summary>
    /// Add-ons, each at its catalog price or its own (<c>override</c>), 100 at most.
    /// </summary>
    [JsonPropertyName("add_ons")]
    public IReadOnlyList<CreateSubscriptionAddOn>? AddOns { get; init; }

    /// <summary>
    /// 1 to 31.
    /// </summary>
    [JsonPropertyName("billing_day_anchor")]
    public int? BillingDayAnchor { get; init; }

    /// <summary>
    /// How its charges differ from its plan's.
    /// </summary>
    [JsonPropertyName("charges")]
    public CreateCharges? Charges { get; init; }

    /// <summary>
    /// Coupon codes, 20 at most.
    /// </summary>
    [JsonPropertyName("coupons")]
    public IReadOnlyList<string>? Coupons { get; init; }

    /// <summary>
    /// Accepted, it converts into its subscription at once; true when left out. False: it is
    /// converted by <c>POST /quotes/{id}/convert</c>.
    /// </summary>
    [JsonPropertyName("create_subscription_on_acceptance")]
    public bool? CreateSubscriptionOnAcceptance { get; init; }

    /// <summary>
    /// Checked when sent: a quote is in its plan's currency; of a plan that bills nothing, in its
    /// customer's currency, else the tenant's.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    /// <summary>
    /// Validated against the tenant's quote property definitions.
    /// </summary>
    [JsonPropertyName("custom_properties")]
    public IReadOnlyDictionary<string, JsonNode>? CustomProperties { get; init; }

    /// <summary>
    /// The customer's id or external id.
    /// </summary>
    [JsonPropertyName("customer")]
    public required string Customer { get; init; }

    /// <summary>The <c>customer_actions</c> property.</summary>
    [JsonPropertyName("customer_actions")]
    public CustomerActions? CustomerActions { get; init; }

    /// <summary>The <c>end_date</c> property.</summary>
    [JsonPropertyName("end_date")]
    public DateOnly? EndDate { get; init; }

    /// <summary>
    /// Past it, an unsigned quote expires.
    /// </summary>
    [JsonPropertyName("expires_at")]
    public DateTimeOffset? ExpiresAt { get; init; }

    /// <summary>
    /// The HubSpot deal it is linked to, by id (advanced quoting).
    /// </summary>
    [JsonPropertyName("hubspot_deal_id")]
    public string? HubspotDealId { get; init; }

    /// <summary>The <c>internal_notes</c> property.</summary>
    [JsonPropertyName("internal_notes")]
    public string? InternalNotes { get; init; }

    /// <summary>The <c>invoicing</c> property.</summary>
    [JsonPropertyName("invoicing")]
    public QuoteInvoicingInput? Invoicing { get; init; }

    /// <summary>
    /// The level of each usage-levels charge, by product code.
    /// </summary>
    [JsonPropertyName("levels")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public IReadOnlyDictionary<string, decimal>? Levels { get; init; }

    /// <summary>
    /// Its own minimum in place of the plan's (Enterprise); the plan's when left out.
    /// </summary>
    [JsonPropertyName("minimum")]
    public QuoteMinimumInput? Minimum { get; init; }

    /// <summary>
    /// Its number; the next of the tenant's when left out.
    /// </summary>
    [JsonPropertyName("number")]
    public string? Number { get; init; }

    /// <summary>
    /// The offer it gives with its subscription: its plan's start offer when left out; <c>none</c>
    /// for none; a catalog offer by id.
    /// </summary>
    [JsonPropertyName("offer")]
    public SubscriptionOfferInput? Offer { get; init; }

    /// <summary>
    /// The option's alias; the first the plan's currency sells when left out.
    /// </summary>
    [JsonPropertyName("option")]
    public string? Option { get; init; }

    /// <summary>
    /// Markdown before the pricing.
    /// </summary>
    [JsonPropertyName("overview")]
    public string? Overview { get; init; }

    /// <summary>
    /// How its subscription's invoices are paid, as <c>POST /subscriptions</c> takes it; as the
    /// invoicing entity offers when left out on create. A replace keeps the quote's when left
    /// out, and clears it on <c>null</c>.
    /// </summary>
    [JsonPropertyName("payment_methods")]
    public PaymentMethods? PaymentMethods { get; init; }

    /// <summary>
    /// Its price schedule (Enterprise), as a subscription's creation names it.
    /// </summary>
    [JsonPropertyName("phases")]
    public IReadOnlyList<CreatePhase>? Phases { get; init; }

    /// <summary>
    /// The plan, by code or id.
    /// </summary>
    [JsonPropertyName("plan")]
    public required string Plan { get; init; }

    /// <summary>
    /// The starting count of each managed quantity its seat charges count, by code.
    /// </summary>
    [JsonPropertyName("quantities")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public IReadOnlyDictionary<string, decimal>? Quantities { get; init; }

    /// <summary>The <c>sections</c> property.</summary>
    [JsonPropertyName("sections")]
    public IReadOnlyList<QuoteSection>? Sections { get; init; }

    /// <summary>The <c>signers</c> property.</summary>
    [JsonPropertyName("signers")]
    public QuoteSigners? Signers { get; init; }

    /// <summary>
    /// The day its subscription starts; the acceptance's when left out.
    /// </summary>
    [JsonPropertyName("start_date")]
    public DateOnly? StartDate { get; init; }

    /// <summary>
    /// Its contract term (Enterprise); a quote with a term has no end date. A lock-in or an
    /// early-termination fee (<c>cancellation</c>) is Enterprise's full contract terms.
    /// </summary>
    [JsonPropertyName("term")]
    public QuoteTerm? Term { get; init; }

    /// <summary>
    /// Markdown after the pricing.
    /// </summary>
    [JsonPropertyName("terms")]
    public string? Terms { get; init; }

    /// <summary>The <c>trial</c> property.</summary>
    [JsonPropertyName("trial")]
    public QuoteTrial? Trial { get; init; }

    /// <summary>
    /// A published version's number; the active one when left out.
    /// </summary>
    [JsonPropertyName("version")]
    public int? Version { get; init; }

    /// <summary>
    /// The volume agreement its subscription joins on conversion, by id (Enterprise); none when
    /// left out or <c>null</c>.
    /// </summary>
    [JsonPropertyName("volume_agreement")]
    public string? VolumeAgreement { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CreateQuote? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Activation, other.Activation)
        && global::Meteroid.Equality.Equal(AddOns, other.AddOns)
        && global::Meteroid.Equality.Equal(BillingDayAnchor, other.BillingDayAnchor)
        && global::Meteroid.Equality.Equal(Charges, other.Charges)
        && global::Meteroid.Equality.Equal(Coupons, other.Coupons)
        && global::Meteroid.Equality.Equal(CreateSubscriptionOnAcceptance, other.CreateSubscriptionOnAcceptance)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(CustomProperties, other.CustomProperties)
        && global::Meteroid.Equality.Equal(Customer, other.Customer)
        && global::Meteroid.Equality.Equal(CustomerActions, other.CustomerActions)
        && global::Meteroid.Equality.Equal(EndDate, other.EndDate)
        && global::Meteroid.Equality.Equal(ExpiresAt, other.ExpiresAt)
        && global::Meteroid.Equality.Equal(HubspotDealId, other.HubspotDealId)
        && global::Meteroid.Equality.Equal(InternalNotes, other.InternalNotes)
        && global::Meteroid.Equality.Equal(Invoicing, other.Invoicing)
        && global::Meteroid.Equality.Equal(Levels, other.Levels)
        && global::Meteroid.Equality.Equal(Minimum, other.Minimum)
        && global::Meteroid.Equality.Equal(Number, other.Number)
        && global::Meteroid.Equality.Equal(Offer, other.Offer)
        && global::Meteroid.Equality.Equal(Option, other.Option)
        && global::Meteroid.Equality.Equal(Overview, other.Overview)
        && global::Meteroid.Equality.Equal(PaymentMethods, other.PaymentMethods)
        && global::Meteroid.Equality.Equal(Phases, other.Phases)
        && global::Meteroid.Equality.Equal(Plan, other.Plan)
        && global::Meteroid.Equality.Equal(Quantities, other.Quantities)
        && global::Meteroid.Equality.Equal(Sections, other.Sections)
        && global::Meteroid.Equality.Equal(Signers, other.Signers)
        && global::Meteroid.Equality.Equal(StartDate, other.StartDate)
        && global::Meteroid.Equality.Equal(Term, other.Term)
        && global::Meteroid.Equality.Equal(Terms, other.Terms)
        && global::Meteroid.Equality.Equal(Trial, other.Trial)
        && global::Meteroid.Equality.Equal(Version, other.Version)
        && global::Meteroid.Equality.Equal(VolumeAgreement, other.VolumeAgreement)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Activation));
        hash.Add(global::Meteroid.Equality.Hash(AddOns));
        hash.Add(global::Meteroid.Equality.Hash(BillingDayAnchor));
        hash.Add(global::Meteroid.Equality.Hash(Charges));
        hash.Add(global::Meteroid.Equality.Hash(Coupons));
        hash.Add(global::Meteroid.Equality.Hash(CreateSubscriptionOnAcceptance));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(CustomProperties));
        hash.Add(global::Meteroid.Equality.Hash(Customer));
        hash.Add(global::Meteroid.Equality.Hash(CustomerActions));
        hash.Add(global::Meteroid.Equality.Hash(EndDate));
        hash.Add(global::Meteroid.Equality.Hash(ExpiresAt));
        hash.Add(global::Meteroid.Equality.Hash(HubspotDealId));
        hash.Add(global::Meteroid.Equality.Hash(InternalNotes));
        hash.Add(global::Meteroid.Equality.Hash(Invoicing));
        hash.Add(global::Meteroid.Equality.Hash(Levels));
        hash.Add(global::Meteroid.Equality.Hash(Minimum));
        hash.Add(global::Meteroid.Equality.Hash(Number));
        hash.Add(global::Meteroid.Equality.Hash(Offer));
        hash.Add(global::Meteroid.Equality.Hash(Option));
        hash.Add(global::Meteroid.Equality.Hash(Overview));
        hash.Add(global::Meteroid.Equality.Hash(PaymentMethods));
        hash.Add(global::Meteroid.Equality.Hash(Phases));
        hash.Add(global::Meteroid.Equality.Hash(Plan));
        hash.Add(global::Meteroid.Equality.Hash(Quantities));
        hash.Add(global::Meteroid.Equality.Hash(Sections));
        hash.Add(global::Meteroid.Equality.Hash(Signers));
        hash.Add(global::Meteroid.Equality.Hash(StartDate));
        hash.Add(global::Meteroid.Equality.Hash(Term));
        hash.Add(global::Meteroid.Equality.Hash(Terms));
        hash.Add(global::Meteroid.Equality.Hash(Trial));
        hash.Add(global::Meteroid.Equality.Hash(Version));
        hash.Add(global::Meteroid.Equality.Hash(VolumeAgreement));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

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
/// A subscription to create: a customer on a published version of a plan, in one of its
/// options, with its seats, levels, price overrides, own charges, add-ons and coupons.
/// </summary>
public sealed partial record CreateSubscription
{
    /// <summary>
    /// What starts it; <c>on_start</c> when left out.
    /// </summary>
    [JsonPropertyName("activation")]
    public Activation? Activation { get; init; }

    /// <summary>
    /// Add-ons bought with it, 100 at most.
    /// </summary>
    [JsonPropertyName("add_ons")]
    public IReadOnlyList<CreateSubscriptionAddOn>? AddOns { get; init; }

    /// <summary>
    /// The day of the month periods start on, 1 to 31; the start date's when left out.
    /// </summary>
    [JsonPropertyName("billing_day_anchor")]
    public int? BillingDayAnchor { get; init; }

    /// <summary>
    /// How its charges differ from its plan's: prices overridden, charges added or left out.
    /// </summary>
    [JsonPropertyName("charges")]
    public CreateCharges? Charges { get; init; }

    /// <summary>
    /// Coupons, by id (<c>cou_…</c>) or code, 20 at most, each checked as a creation redeems it
    /// (a refusal at <c>/coupons/*</c>).
    /// </summary>
    [JsonPropertyName("coupons")]
    public IReadOnlyList<string>? Coupons { get; init; }

    /// <summary>
    /// What it is sold in (ISO 4217): its customer's, another refused (no need to send it). A
    /// customer without one buys in the one sent, required unless the plan bills nothing, and
    /// adopts it once billed.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    /// <summary>
    /// Validated against the tenant's custom property definitions.
    /// </summary>
    [JsonPropertyName("custom_properties")]
    public IReadOnlyDictionary<string, JsonNode>? CustomProperties { get; init; }

    /// <summary>
    /// The customer's id, or its external id.
    /// </summary>
    [JsonPropertyName("customer")]
    public required string Customer { get; init; }

    /// <summary>
    /// The day it stops renewing and completes; it renews until cancelled when left out.
    /// </summary>
    [JsonPropertyName("end_date")]
    public DateOnly? EndDate { get; init; }

    /// <summary>
    /// The subscription's own entitlement rows, above its plan's (<c>set</c> only).
    /// </summary>
    [JsonPropertyName("entitlement_overrides")]
    public IReadOnlyList<EntitlementInput>? EntitlementOverrides { get; init; }

    /// <summary>
    /// The integrator's own id, unique per tenant, 1 to 255 bytes; paths take it in place of the
    /// id. One taken answers <c>409 code_taken</c>.
    /// </summary>
    [JsonPropertyName("external_id")]
    public string? ExternalId { get; init; }

    /// <summary>
    /// How it is invoiced.
    /// </summary>
    [JsonPropertyName("invoicing")]
    public InvoicingInput? Invoicing { get; init; }

    /// <summary>
    /// The level of each usage-levels charge, by product code, as the usage it includes:
    /// <c>{"api": "10000"}</c>. The lowest when left out.
    /// </summary>
    [JsonPropertyName("levels")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public IReadOnlyDictionary<string, decimal>? Levels { get; init; }

    /// <summary>
    /// Its minimum: the plan's when left out, none, or its own (Enterprise).
    /// </summary>
    [JsonPropertyName("minimum")]
    public SubscriptionMinimumInput? Minimum { get; init; }

    /// <summary>
    /// What it is given beside its plan: its trial and grants. Left out, the plan's start offer,
    /// nothing when the customer already had it; <c>plan</c> or a catalog offer the
    /// customer already had is refused (<c>already_redeemed</c> at <c>/offer</c>).
    /// </summary>
    [JsonPropertyName("offer")]
    public SubscriptionOfferInput? Offer { get; init; }

    /// <summary>
    /// The option's alias; the first the currency sells when left out.
    /// </summary>
    [JsonPropertyName("option")]
    public string? Option { get; init; }

    /// <summary>
    /// How its invoices are paid; as its invoicing entity offers when left out.
    /// </summary>
    [JsonPropertyName("payment_methods")]
    public PaymentMethods? PaymentMethods { get; init; }

    /// <summary>
    /// Its phases, in place of its plan version's: the plan's when left out, none when empty.
    /// Phases of its own are Enterprise.
    /// </summary>
    [JsonPropertyName("phases")]
    public IReadOnlyList<CreatePhase>? Phases { get; init; }

    /// <summary>
    /// The plan, by code or id.
    /// </summary>
    [JsonPropertyName("plan")]
    public required string Plan { get; init; }

    /// <summary>
    /// How the customer portal treats it (a plan feature): a portal policy in place of its
    /// plan's default, and actions set over the policy. Left out, it follows its plan's default.
    /// </summary>
    [JsonPropertyName("portal")]
    public SubscriptionPortalInput? Portal { get; init; }

    /// <summary>
    /// The starting count of each managed quantity its seat charges count, by code: <c>{"users": "12"}</c>.
    /// </summary>
    [JsonPropertyName("quantities")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public IReadOnlyDictionary<string, decimal>? Quantities { get; init; }

    /// <summary>
    /// A stored resource of the customer to subscribe for, <c>{"id": …}</c> or
    /// <c>{"type": …, "key": …}</c>; the whole customer when left out.
    /// </summary>
    [JsonPropertyName("resource")]
    public ResourceName? Resource { get; init; }

    /// <summary>
    /// With a past <c>start_date</c>: no invoice for the periods before the current one, which it
    /// starts in (a subscription moved from another system). False when left out.
    /// </summary>
    [JsonPropertyName("skip_past_invoices")]
    public bool? SkipPastInvoices { get; init; }

    /// <summary>
    /// The day it starts; today when left out. A past date bills the periods since, unless
    /// <c>skip_past_invoices</c>.
    /// </summary>
    [JsonPropertyName("start_date")]
    public DateOnly? StartDate { get; init; }

    /// <summary>
    /// Its contract term, in place of its plan version's default (Enterprise): the plan's when
    /// left out, none when <c>null</c>.
    /// </summary>
    [JsonPropertyName("term")]
    public QuoteTerm? Term { get; init; }

    /// <summary>
    /// A trial in place of the chosen offer's: none, or one of its own terms. Left out (or
    /// <c>null</c>), the chosen offer's.
    /// </summary>
    [JsonPropertyName("trial")]
    public SubscriptionTrialInput? Trial { get; init; }

    /// <summary>
    /// A published version's number; the active one when left out.
    /// </summary>
    [JsonPropertyName("version")]
    public int? Version { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CreateSubscription? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Activation, other.Activation)
        && global::Meteroid.Equality.Equal(AddOns, other.AddOns)
        && global::Meteroid.Equality.Equal(BillingDayAnchor, other.BillingDayAnchor)
        && global::Meteroid.Equality.Equal(Charges, other.Charges)
        && global::Meteroid.Equality.Equal(Coupons, other.Coupons)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(CustomProperties, other.CustomProperties)
        && global::Meteroid.Equality.Equal(Customer, other.Customer)
        && global::Meteroid.Equality.Equal(EndDate, other.EndDate)
        && global::Meteroid.Equality.Equal(EntitlementOverrides, other.EntitlementOverrides)
        && global::Meteroid.Equality.Equal(ExternalId, other.ExternalId)
        && global::Meteroid.Equality.Equal(Invoicing, other.Invoicing)
        && global::Meteroid.Equality.Equal(Levels, other.Levels)
        && global::Meteroid.Equality.Equal(Minimum, other.Minimum)
        && global::Meteroid.Equality.Equal(Offer, other.Offer)
        && global::Meteroid.Equality.Equal(Option, other.Option)
        && global::Meteroid.Equality.Equal(PaymentMethods, other.PaymentMethods)
        && global::Meteroid.Equality.Equal(Phases, other.Phases)
        && global::Meteroid.Equality.Equal(Plan, other.Plan)
        && global::Meteroid.Equality.Equal(Portal, other.Portal)
        && global::Meteroid.Equality.Equal(Quantities, other.Quantities)
        && global::Meteroid.Equality.Equal(Resource, other.Resource)
        && global::Meteroid.Equality.Equal(SkipPastInvoices, other.SkipPastInvoices)
        && global::Meteroid.Equality.Equal(StartDate, other.StartDate)
        && global::Meteroid.Equality.Equal(Term, other.Term)
        && global::Meteroid.Equality.Equal(Trial, other.Trial)
        && global::Meteroid.Equality.Equal(Version, other.Version)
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
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(CustomProperties));
        hash.Add(global::Meteroid.Equality.Hash(Customer));
        hash.Add(global::Meteroid.Equality.Hash(EndDate));
        hash.Add(global::Meteroid.Equality.Hash(EntitlementOverrides));
        hash.Add(global::Meteroid.Equality.Hash(ExternalId));
        hash.Add(global::Meteroid.Equality.Hash(Invoicing));
        hash.Add(global::Meteroid.Equality.Hash(Levels));
        hash.Add(global::Meteroid.Equality.Hash(Minimum));
        hash.Add(global::Meteroid.Equality.Hash(Offer));
        hash.Add(global::Meteroid.Equality.Hash(Option));
        hash.Add(global::Meteroid.Equality.Hash(PaymentMethods));
        hash.Add(global::Meteroid.Equality.Hash(Phases));
        hash.Add(global::Meteroid.Equality.Hash(Plan));
        hash.Add(global::Meteroid.Equality.Hash(Portal));
        hash.Add(global::Meteroid.Equality.Hash(Quantities));
        hash.Add(global::Meteroid.Equality.Hash(Resource));
        hash.Add(global::Meteroid.Equality.Hash(SkipPastInvoices));
        hash.Add(global::Meteroid.Equality.Hash(StartDate));
        hash.Add(global::Meteroid.Equality.Hash(Term));
        hash.Add(global::Meteroid.Equality.Hash(Trial));
        hash.Add(global::Meteroid.Equality.Hash(Version));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

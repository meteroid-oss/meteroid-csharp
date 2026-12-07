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
/// A subscription read whole.
/// </summary>
public sealed partial record Subscription
{
    /// <summary>
    /// What starts it.
    /// </summary>
    [JsonPropertyName("activation")]
    public required Activation Activation { get; init; }

    /// <summary>
    /// The day of the month its periods start on, 1 to 31 (a shorter month starts its period on
    /// its last day).
    /// </summary>
    [JsonPropertyName("billing_day_anchor")]
    public required int BillingDayAnchor { get; init; }

    /// <summary>
    /// How often it renews.
    /// </summary>
    [JsonPropertyName("cadence")]
    public required Cadence Cadence { get; init; }

    /// <summary>
    /// When it was created.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// What it is billed in (ISO 4217). A subscription billing nothing follows its customer's
    /// currency until it bills (<c>currency_provisional</c>).
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    /// <summary>
    /// Its currency follows its customer's: it bills nothing yet, and the first money it bills
    /// fixes it (ADR-0028).
    /// </summary>
    [JsonPropertyName("currency_provisional")]
    public required bool CurrencyProvisional { get; init; }

    /// <summary>
    /// The billing period it is in.
    /// </summary>
    [JsonPropertyName("current_period")]
    public required CurrentPeriod CurrentPeriod { get; init; }

    /// <summary>
    /// Values of the tenant's subscription properties, by key.
    /// </summary>
    [JsonPropertyName("custom_properties")]
    public required IReadOnlyDictionary<string, JsonNode> CustomProperties { get; init; }

    /// <summary>
    /// The customer billed.
    /// </summary>
    [JsonPropertyName("customer")]
    public required CustomerRef Customer { get; init; }

    /// <summary>
    /// Its start, end, billing start, activation and ending.
    /// </summary>
    [JsonPropertyName("dates")]
    public required Dates Dates { get; init; }

    /// <summary>
    /// The integrator's own id, unique per tenant; paths take it in place of the id.
    /// </summary>
    [JsonPropertyName("external_id")]
    public string? ExternalId { get; init; }

    /// <summary>
    /// What the offers applied to it give: each grant with its window, where it came from and
    /// what it wrote.
    /// </summary>
    [JsonPropertyName("grants")]
    public required IReadOnlyList<SubscriptionGrant> Grants { get; init; }

    /// <summary>
    /// The subscription's id, <c>sub_…</c>.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    /// How it is invoiced.
    /// </summary>
    [JsonPropertyName("invoicing")]
    public required Invoicing Invoicing { get; init; }

    /// <summary>
    /// Monthly recurring revenue, tax excluded.
    /// </summary>
    [JsonPropertyName("mrr")]
    public required Money Mrr { get; init; }

    /// <summary>
    /// How its invoices are paid; absent: as its invoicing entity offers.
    /// </summary>
    [JsonPropertyName("payment_methods")]
    public PaymentMethods? PaymentMethods { get; init; }

    /// <summary>
    /// The plan, with the version and option it is on.
    /// </summary>
    [JsonPropertyName("plan")]
    public required PlanRef Plan { get; init; }

    /// <summary>
    /// The stored resource it is for (a workspace, a project), fixed once active: it bills the
    /// metrics attributed to that resource's type, for the events carrying its key value. Absent:
    /// the whole customer.
    /// </summary>
    [JsonPropertyName("resource")]
    public ResourceRef? Resource { get; init; }

    /// <summary>
    /// Where it is in its life.
    /// </summary>
    [JsonPropertyName("status")]
    public required SubscriptionStatus Status { get; init; }

    /// <summary>
    /// Its prices are quoted tax included (its plan version's, when it was created).
    /// </summary>
    [JsonPropertyName("tax_inclusive")]
    public required bool TaxInclusive { get; init; }

    /// <summary>
    /// Its trial; absent when it has none.
    /// </summary>
    [JsonPropertyName("trial")]
    public SubscriptionTrial? Trial { get; init; }

    /// <summary>
    /// When it, or anything read of it, last changed.
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The add-ons it holds.
    /// </summary>
    [JsonPropertyName("add_ons")]
    public required IReadOnlyList<SubscribedAddOn> AddOns { get; init; }

    /// <summary>
    /// The cancellation waiting for its date; absent when none is scheduled.
    /// </summary>
    [JsonPropertyName("cancellation")]
    public Cancellation? Cancellation { get; init; }

    /// <summary>
    /// The charges it bills: its plan's, its add-ons' and those added to it.
    /// </summary>
    [JsonPropertyName("charges")]
    public required IReadOnlyList<SubscriptionCharge> Charges { get; init; }

    /// <summary>
    /// Answered by <c>POST /subscriptions</c> with <c>activation: on_checkout</c>: the checkout session
    /// the customer pays on, which activates it. Absent otherwise.
    /// </summary>
    [JsonPropertyName("checkout_session")]
    public SubscriptionCheckout? CheckoutSession { get; init; }

    /// <summary>
    /// What its contract bills once, apart from its charges: an early-termination fee, a
    /// milestone of its payment schedule billed or billed by its ending. Absent when none.
    /// </summary>
    [JsonPropertyName("contract_charges")]
    public IReadOnlyList<ContractCharge>? ContractCharges { get; init; }

    /// <summary>
    /// The codes redeemed on it, oldest first: a code's own discount, or the offer it gives.
    /// </summary>
    [JsonPropertyName("coupons")]
    public required IReadOnlyList<AppliedCoupon> Coupons { get; init; }

    /// <summary>
    /// Its own entitlement rows, the subscription tier (<c>set</c> only).
    /// </summary>
    [JsonPropertyName("entitlement_overrides")]
    public required IReadOnlyList<Entitlement> EntitlementOverrides { get; init; }

    /// <summary>
    /// The level of each usage-levels charge, by product code, as the usage it includes:
    /// <c>{"api": "10000"}</c>, its free level too (whose charge reads as an allowance, a <c>usage</c>
    /// charge with <c>included</c> and its overage price).
    /// </summary>
    [JsonPropertyName("levels")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public required IReadOnlyDictionary<string, decimal> Levels { get; init; }

    /// <summary>
    /// With <c>metric_not_attributed</c>: the codes of the metrics it prices that are not attributed
    /// to its resource's type, so it bills none of their usage.
    /// </summary>
    [JsonPropertyName("metrics_not_attributed")]
    public required IReadOnlyList<string> MetricsNotAttributed { get; init; }

    /// <summary>
    /// The floor on what it is billed each period; absent when it has none.
    /// </summary>
    [JsonPropertyName("minimum")]
    public Minimum? Minimum { get; init; }

    /// <summary>
    /// How the customer portal treats it: its own portal policy and the actions it sets over the
    /// policy it follows.
    /// </summary>
    [JsonPropertyName("portal")]
    public SubscriptionPortal? Portal { get; init; }

    /// <summary>
    /// The managed quantities it holds (seats), by code.
    /// </summary>
    [JsonPropertyName("quantities")]
    public required IReadOnlyDictionary<string, QuantityState> Quantities { get; init; }

    /// <summary>
    /// The changes waiting for their date, soonest first.
    /// </summary>
    [JsonPropertyName("schedule")]
    public required IReadOnlyList<ScheduledChange> Schedule { get; init; }

    /// <summary>
    /// Read whole, what it is sold with as it stands: <c>plan_sold_for_mismatch</c> (the plan is sold
    /// for another resource type than the subscription's resource, or for the customer),
    /// <c>metric_not_attributed</c> (its resource never bills some metrics it prices).
    /// </summary>
    [JsonPropertyName("warnings")]
    public required IReadOnlyList<string> Warnings { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(Subscription? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Activation, other.Activation)
        && global::Meteroid.Equality.Equal(BillingDayAnchor, other.BillingDayAnchor)
        && global::Meteroid.Equality.Equal(Cadence, other.Cadence)
        && global::Meteroid.Equality.Equal(CreatedAt, other.CreatedAt)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(CurrencyProvisional, other.CurrencyProvisional)
        && global::Meteroid.Equality.Equal(CurrentPeriod, other.CurrentPeriod)
        && global::Meteroid.Equality.Equal(CustomProperties, other.CustomProperties)
        && global::Meteroid.Equality.Equal(Customer, other.Customer)
        && global::Meteroid.Equality.Equal(Dates, other.Dates)
        && global::Meteroid.Equality.Equal(ExternalId, other.ExternalId)
        && global::Meteroid.Equality.Equal(Grants, other.Grants)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(Invoicing, other.Invoicing)
        && global::Meteroid.Equality.Equal(Mrr, other.Mrr)
        && global::Meteroid.Equality.Equal(PaymentMethods, other.PaymentMethods)
        && global::Meteroid.Equality.Equal(Plan, other.Plan)
        && global::Meteroid.Equality.Equal(Resource, other.Resource)
        && global::Meteroid.Equality.Equal(Status, other.Status)
        && global::Meteroid.Equality.Equal(TaxInclusive, other.TaxInclusive)
        && global::Meteroid.Equality.Equal(Trial, other.Trial)
        && global::Meteroid.Equality.Equal(UpdatedAt, other.UpdatedAt)
        && global::Meteroid.Equality.Equal(AddOns, other.AddOns)
        && global::Meteroid.Equality.Equal(Cancellation, other.Cancellation)
        && global::Meteroid.Equality.Equal(Charges, other.Charges)
        && global::Meteroid.Equality.Equal(CheckoutSession, other.CheckoutSession)
        && global::Meteroid.Equality.Equal(ContractCharges, other.ContractCharges)
        && global::Meteroid.Equality.Equal(Coupons, other.Coupons)
        && global::Meteroid.Equality.Equal(EntitlementOverrides, other.EntitlementOverrides)
        && global::Meteroid.Equality.Equal(Levels, other.Levels)
        && global::Meteroid.Equality.Equal(MetricsNotAttributed, other.MetricsNotAttributed)
        && global::Meteroid.Equality.Equal(Minimum, other.Minimum)
        && global::Meteroid.Equality.Equal(Portal, other.Portal)
        && global::Meteroid.Equality.Equal(Quantities, other.Quantities)
        && global::Meteroid.Equality.Equal(Schedule, other.Schedule)
        && global::Meteroid.Equality.Equal(Warnings, other.Warnings)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Activation));
        hash.Add(global::Meteroid.Equality.Hash(BillingDayAnchor));
        hash.Add(global::Meteroid.Equality.Hash(Cadence));
        hash.Add(global::Meteroid.Equality.Hash(CreatedAt));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(CurrencyProvisional));
        hash.Add(global::Meteroid.Equality.Hash(CurrentPeriod));
        hash.Add(global::Meteroid.Equality.Hash(CustomProperties));
        hash.Add(global::Meteroid.Equality.Hash(Customer));
        hash.Add(global::Meteroid.Equality.Hash(Dates));
        hash.Add(global::Meteroid.Equality.Hash(ExternalId));
        hash.Add(global::Meteroid.Equality.Hash(Grants));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(Invoicing));
        hash.Add(global::Meteroid.Equality.Hash(Mrr));
        hash.Add(global::Meteroid.Equality.Hash(PaymentMethods));
        hash.Add(global::Meteroid.Equality.Hash(Plan));
        hash.Add(global::Meteroid.Equality.Hash(Resource));
        hash.Add(global::Meteroid.Equality.Hash(Status));
        hash.Add(global::Meteroid.Equality.Hash(TaxInclusive));
        hash.Add(global::Meteroid.Equality.Hash(Trial));
        hash.Add(global::Meteroid.Equality.Hash(UpdatedAt));
        hash.Add(global::Meteroid.Equality.Hash(AddOns));
        hash.Add(global::Meteroid.Equality.Hash(Cancellation));
        hash.Add(global::Meteroid.Equality.Hash(Charges));
        hash.Add(global::Meteroid.Equality.Hash(CheckoutSession));
        hash.Add(global::Meteroid.Equality.Hash(ContractCharges));
        hash.Add(global::Meteroid.Equality.Hash(Coupons));
        hash.Add(global::Meteroid.Equality.Hash(EntitlementOverrides));
        hash.Add(global::Meteroid.Equality.Hash(Levels));
        hash.Add(global::Meteroid.Equality.Hash(MetricsNotAttributed));
        hash.Add(global::Meteroid.Equality.Hash(Minimum));
        hash.Add(global::Meteroid.Equality.Hash(Portal));
        hash.Add(global::Meteroid.Equality.Hash(Quantities));
        hash.Add(global::Meteroid.Equality.Hash(Schedule));
        hash.Add(global::Meteroid.Equality.Hash(Warnings));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

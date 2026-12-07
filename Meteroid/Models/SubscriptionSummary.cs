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
/// A subscription as lists read it: what the subscription itself holds. A single read adds
/// its charges, levels, quantities, add-ons, coupons, schedule, cancellation, minimum and portal
/// (<c>Subscription</c>).
/// </summary>
public sealed partial record SubscriptionSummary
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

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(SubscriptionSummary? other) =>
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
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

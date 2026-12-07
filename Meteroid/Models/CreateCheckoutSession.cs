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
/// A hosted checkout of a plan to create, its purchase named as <c>POST /subscriptions</c> names it.
/// </summary>
public sealed partial record CreateCheckoutSession
{
    /// <summary>
    /// Add-ons bought with it, 100 at most.
    /// </summary>
    [JsonPropertyName("add_ons")]
    public IReadOnlyList<AddOnPurchase>? AddOns { get; init; }

    /// <summary>
    /// The day of the month periods start on, 1 to 31; the start date's when left out.
    /// </summary>
    [JsonPropertyName("billing_day_anchor")]
    public int? BillingDayAnchor { get; init; }

    /// <summary>
    /// Absolute http(s) URL offered to the customer to leave without paying.
    /// </summary>
    [JsonPropertyName("cancel_url")]
    public string? CancelUrl { get; init; }

    /// <summary>
    /// How its charges differ from its plan's: prices overridden, charges added or left out.
    /// </summary>
    [JsonPropertyName("charges")]
    public CreateCharges? Charges { get; init; }

    /// <summary>
    /// Coupons, by id (<c>cou_…</c>) or code, 20 at most, each checked at <c>/coupons/*</c> and redeemed
    /// when it is paid.
    /// </summary>
    [JsonPropertyName("coupons")]
    public IReadOnlyList<string>? Coupons { get; init; }

    /// <summary>
    /// What it is sold in (ISO 4217): its customer's, another refused (no need to send it). A
    /// customer without one buys in the one sent, required unless the plan bills nothing, and
    /// takes it on with the session.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    /// <summary>
    /// The customer's id, or its external id.
    /// </summary>
    [JsonPropertyName("customer")]
    public required string Customer { get; init; }

    /// <summary>
    /// The day the subscription stops renewing; it renews until cancelled when left out.
    /// </summary>
    [JsonPropertyName("end_date")]
    public DateOnly? EndDate { get; init; }

    /// <summary>
    /// Hours before it expires, 1 to 8760: 1 by default, 0 for never.
    /// </summary>
    [JsonPropertyName("expires_in_hours")]
    public int? ExpiresInHours { get; init; }

    /// <summary>
    /// How the subscription it creates is invoiced.
    /// </summary>
    [JsonPropertyName("invoicing")]
    public InvoicingInput? Invoicing { get; init; }

    /// <summary>
    /// The level of each usage-levels charge, by product code, as the usage it includes.
    /// </summary>
    [JsonPropertyName("levels")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public IReadOnlyDictionary<string, decimal>? Levels { get; init; }

    /// <summary>
    /// The integrator's own key-value data, kept with the session and read back as sent.
    /// </summary>
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, JsonNode>? Metadata { get; init; }

    /// <summary>
    /// What the subscription it creates is given beside its plan: its trial and grants. Left
    /// out, the plan's start offer, nothing when the customer already had it; <c>plan</c> or a
    /// catalog offer the customer already had is refused (<c>already_redeemed</c>).
    /// </summary>
    [JsonPropertyName("offer")]
    public SubscriptionOfferInput? Offer { get; init; }

    /// <summary>
    /// The option's alias; the first the currency sells when left out.
    /// </summary>
    [JsonPropertyName("option")]
    public string? Option { get; init; }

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

    /// <summary>
    /// A stored resource of the customer the subscription is for, <c>{"id": …}</c> or
    /// <c>{"type": …, "key": …}</c>; the whole customer when left out.
    /// </summary>
    [JsonPropertyName("resource")]
    public ResourceName? Resource { get; init; }

    /// <summary>
    /// When billing starts, today or later; the day it is paid when left out or passed by then.
    /// </summary>
    [JsonPropertyName("start_date")]
    public DateOnly? StartDate { get; init; }

    /// <summary>
    /// Absolute http(s) URL the customer is sent to once paid, <c>checkout_session_id</c> appended.
    /// </summary>
    [JsonPropertyName("success_url")]
    public string? SuccessUrl { get; init; }

    /// <summary>
    /// A trial in place of the chosen offer's: none, or one of its own terms. Left out, the
    /// chosen offer's.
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
    public bool Equals(CreateCheckoutSession? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AddOns, other.AddOns)
        && global::Meteroid.Equality.Equal(BillingDayAnchor, other.BillingDayAnchor)
        && global::Meteroid.Equality.Equal(CancelUrl, other.CancelUrl)
        && global::Meteroid.Equality.Equal(Charges, other.Charges)
        && global::Meteroid.Equality.Equal(Coupons, other.Coupons)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(Customer, other.Customer)
        && global::Meteroid.Equality.Equal(EndDate, other.EndDate)
        && global::Meteroid.Equality.Equal(ExpiresInHours, other.ExpiresInHours)
        && global::Meteroid.Equality.Equal(Invoicing, other.Invoicing)
        && global::Meteroid.Equality.Equal(Levels, other.Levels)
        && global::Meteroid.Equality.Equal(Metadata, other.Metadata)
        && global::Meteroid.Equality.Equal(Offer, other.Offer)
        && global::Meteroid.Equality.Equal(Option, other.Option)
        && global::Meteroid.Equality.Equal(Plan, other.Plan)
        && global::Meteroid.Equality.Equal(Quantities, other.Quantities)
        && global::Meteroid.Equality.Equal(Resource, other.Resource)
        && global::Meteroid.Equality.Equal(StartDate, other.StartDate)
        && global::Meteroid.Equality.Equal(SuccessUrl, other.SuccessUrl)
        && global::Meteroid.Equality.Equal(Trial, other.Trial)
        && global::Meteroid.Equality.Equal(Version, other.Version)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AddOns));
        hash.Add(global::Meteroid.Equality.Hash(BillingDayAnchor));
        hash.Add(global::Meteroid.Equality.Hash(CancelUrl));
        hash.Add(global::Meteroid.Equality.Hash(Charges));
        hash.Add(global::Meteroid.Equality.Hash(Coupons));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(Customer));
        hash.Add(global::Meteroid.Equality.Hash(EndDate));
        hash.Add(global::Meteroid.Equality.Hash(ExpiresInHours));
        hash.Add(global::Meteroid.Equality.Hash(Invoicing));
        hash.Add(global::Meteroid.Equality.Hash(Levels));
        hash.Add(global::Meteroid.Equality.Hash(Metadata));
        hash.Add(global::Meteroid.Equality.Hash(Offer));
        hash.Add(global::Meteroid.Equality.Hash(Option));
        hash.Add(global::Meteroid.Equality.Hash(Plan));
        hash.Add(global::Meteroid.Equality.Hash(Quantities));
        hash.Add(global::Meteroid.Equality.Hash(Resource));
        hash.Add(global::Meteroid.Equality.Hash(StartDate));
        hash.Add(global::Meteroid.Equality.Hash(SuccessUrl));
        hash.Add(global::Meteroid.Equality.Hash(Trial));
        hash.Add(global::Meteroid.Equality.Hash(Version));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

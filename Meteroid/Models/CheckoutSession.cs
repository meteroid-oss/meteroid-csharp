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
/// A hosted checkout: the customer pays on <c>url</c>, which creates (or changes) the subscription.
/// The quantities, levels and charges asked are the page's and the subscription's, not read back
/// here; a list item carries no <c>url</c> (read it on the session).
/// </summary>
public sealed partial record CheckoutSession
{
    /// <summary>
    /// The add-ons bought with it.
    /// </summary>
    [JsonPropertyName("add_ons")]
    public required IReadOnlyList<CheckoutAddOn> AddOns { get; init; }

    /// <summary>
    /// What the subscription bills each period once its trial ends; read on a single session
    /// with a trial.
    /// </summary>
    [JsonPropertyName("after_trial")]
    public AfterTrial? AfterTrial { get; init; }

    /// <summary>
    /// The day of the month periods start on; the start date's when absent.
    /// </summary>
    [JsonPropertyName("billing_day_anchor")]
    public int? BillingDayAnchor { get; init; }

    /// <summary>
    /// Where the customer may leave to without paying.
    /// </summary>
    [JsonPropertyName("cancel_url")]
    public string? CancelUrl { get; init; }

    /// <summary>
    /// When it was paid.
    /// </summary>
    [JsonPropertyName("completed_at")]
    public DateTimeOffset? CompletedAt { get; init; }

    /// <summary>
    /// A coupon deleted since the session was created is left out.
    /// </summary>
    [JsonPropertyName("coupons")]
    public required IReadOnlyList<CouponRef> Coupons { get; init; }

    /// <summary>
    /// When it was created.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The customer checking out.
    /// </summary>
    [JsonPropertyName("customer")]
    public required CustomerRef Customer { get; init; }

    /// <summary>
    /// The day the subscription stops renewing; it renews until cancelled when absent.
    /// </summary>
    [JsonPropertyName("end_date")]
    public DateOnly? EndDate { get; init; }

    /// <summary>
    /// Absent: it never expires.
    /// </summary>
    [JsonPropertyName("expires_at")]
    public DateTimeOffset? ExpiresAt { get; init; }

    /// <summary>
    /// The session's id.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    /// The invoicing terms of the subscription it creates.
    /// </summary>
    [JsonPropertyName("invoicing")]
    public required CheckoutInvoicing Invoicing { get; init; }

    /// <summary>
    /// The integrator's own key-value data, as sent.
    /// </summary>
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, JsonNode>? Metadata { get; init; }

    /// <summary>
    /// With <c>metric_not_attributed</c>: the codes of the metrics it prices that are not attributed
    /// to its resource's type, so its subscription would bill none of their usage.
    /// </summary>
    [JsonPropertyName("metrics_not_attributed")]
    public IReadOnlyList<string>? MetricsNotAttributed { get; init; }

    /// <summary>
    /// What the subscription it creates is given beside its plan, as asked; absent when left out
    /// (the plan's start offer, nothing when the customer already had it).
    /// </summary>
    [JsonPropertyName("offer")]
    public SubscriptionOfferInput? Offer { get; init; }

    /// <summary>
    /// The plan bought, with its version and option.
    /// </summary>
    [JsonPropertyName("plan")]
    public required PlanRef Plan { get; init; }

    /// <summary>
    /// The resource the subscription is for; none: the whole customer.
    /// </summary>
    [JsonPropertyName("resource")]
    public ResourceRef? Resource { get; init; }

    /// <summary>
    /// When billing starts; the day it is paid when absent.
    /// </summary>
    [JsonPropertyName("start_date")]
    public DateOnly? StartDate { get; init; }

    /// <summary>
    /// Where it stands.
    /// </summary>
    [JsonPropertyName("status")]
    public required CheckoutStatus Status { get; init; }

    /// <summary>
    /// The subscription created (or changed) by the checkout.
    /// </summary>
    [JsonPropertyName("subscription")]
    public SubscriptionRef? Subscription { get; init; }

    /// <summary>
    /// Where the customer is sent once paid, <c>checkout_session_id</c> appended.
    /// </summary>
    [JsonPropertyName("success_url")]
    public string? SuccessUrl { get; init; }

    /// <summary>
    /// The trial the subscription it creates asks for, as sent, its plans by code; absent when
    /// left out (the chosen offer's).
    /// </summary>
    [JsonPropertyName("trial")]
    public SubscriptionTrialInput? Trial { get; init; }

    /// <summary>
    /// What it buys.
    /// </summary>
    [JsonPropertyName("type")]
    public required CheckoutKind Type { get; init; }

    /// <summary>
    /// The hosted page, while the customer can pay.
    /// </summary>
    [JsonPropertyName("url")]
    public string? Url { get; init; }

    /// <summary>
    /// On creation, what its subscription would be accepted with: <c>plan_sold_for_mismatch</c> (the
    /// plan is sold for another target), <c>metric_not_attributed</c> (its resource would never bill
    /// some metrics it prices).
    /// </summary>
    [JsonPropertyName("warnings")]
    public IReadOnlyList<string>? Warnings { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CheckoutSession? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AddOns, other.AddOns)
        && global::Meteroid.Equality.Equal(AfterTrial, other.AfterTrial)
        && global::Meteroid.Equality.Equal(BillingDayAnchor, other.BillingDayAnchor)
        && global::Meteroid.Equality.Equal(CancelUrl, other.CancelUrl)
        && global::Meteroid.Equality.Equal(CompletedAt, other.CompletedAt)
        && global::Meteroid.Equality.Equal(Coupons, other.Coupons)
        && global::Meteroid.Equality.Equal(CreatedAt, other.CreatedAt)
        && global::Meteroid.Equality.Equal(Customer, other.Customer)
        && global::Meteroid.Equality.Equal(EndDate, other.EndDate)
        && global::Meteroid.Equality.Equal(ExpiresAt, other.ExpiresAt)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(Invoicing, other.Invoicing)
        && global::Meteroid.Equality.Equal(Metadata, other.Metadata)
        && global::Meteroid.Equality.Equal(MetricsNotAttributed, other.MetricsNotAttributed)
        && global::Meteroid.Equality.Equal(Offer, other.Offer)
        && global::Meteroid.Equality.Equal(Plan, other.Plan)
        && global::Meteroid.Equality.Equal(Resource, other.Resource)
        && global::Meteroid.Equality.Equal(StartDate, other.StartDate)
        && global::Meteroid.Equality.Equal(Status, other.Status)
        && global::Meteroid.Equality.Equal(Subscription, other.Subscription)
        && global::Meteroid.Equality.Equal(SuccessUrl, other.SuccessUrl)
        && global::Meteroid.Equality.Equal(Trial, other.Trial)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(Url, other.Url)
        && global::Meteroid.Equality.Equal(Warnings, other.Warnings)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AddOns));
        hash.Add(global::Meteroid.Equality.Hash(AfterTrial));
        hash.Add(global::Meteroid.Equality.Hash(BillingDayAnchor));
        hash.Add(global::Meteroid.Equality.Hash(CancelUrl));
        hash.Add(global::Meteroid.Equality.Hash(CompletedAt));
        hash.Add(global::Meteroid.Equality.Hash(Coupons));
        hash.Add(global::Meteroid.Equality.Hash(CreatedAt));
        hash.Add(global::Meteroid.Equality.Hash(Customer));
        hash.Add(global::Meteroid.Equality.Hash(EndDate));
        hash.Add(global::Meteroid.Equality.Hash(ExpiresAt));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(Invoicing));
        hash.Add(global::Meteroid.Equality.Hash(Metadata));
        hash.Add(global::Meteroid.Equality.Hash(MetricsNotAttributed));
        hash.Add(global::Meteroid.Equality.Hash(Offer));
        hash.Add(global::Meteroid.Equality.Hash(Plan));
        hash.Add(global::Meteroid.Equality.Hash(Resource));
        hash.Add(global::Meteroid.Equality.Hash(StartDate));
        hash.Add(global::Meteroid.Equality.Hash(Status));
        hash.Add(global::Meteroid.Equality.Hash(Subscription));
        hash.Add(global::Meteroid.Equality.Hash(SuccessUrl));
        hash.Add(global::Meteroid.Equality.Hash(Trial));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(Url));
        hash.Add(global::Meteroid.Equality.Hash(Warnings));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

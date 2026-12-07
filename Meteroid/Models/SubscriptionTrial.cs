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
/// The subscription's trial, the free period before it is billed, as recorded at its start;
/// absent when it has none. Lists carry its <c>status</c>, <c>days</c> and dates; the rest is read on a
/// single subscription.
/// </summary>
public sealed partial record SubscriptionTrial
{
    /// <summary>
    /// What its end does.
    /// </summary>
    [JsonPropertyName("at_end")]
    public TrialAtEnd? AtEnd { get; init; }

    /// <summary>
    /// The day billing starts when the subscription converts: its end.
    /// </summary>
    [JsonPropertyName("billing_start_date")]
    public required DateOnly BillingStartDate { get; init; }

    /// <summary>
    /// Its length in days, from its start.
    /// </summary>
    [JsonPropertyName("days")]
    public required int Days { get; init; }

    /// <summary>
    /// Exclusive: the day after its last.
    /// </summary>
    [JsonPropertyName("end_date")]
    public required DateOnly EndDate { get; init; }

    /// <summary>
    /// When it ended; absent while it runs.
    /// </summary>
    [JsonPropertyName("ended_at")]
    public DateTimeOffset? EndedAt { get; init; }

    /// <summary>
    /// The plan whose entitlements it gives over the subscription's own; none: its own.
    /// </summary>
    [JsonPropertyName("entitlements_from")]
    public PlanRef? EntitlementsFrom { get; init; }

    /// <summary>
    /// What its end is estimated to charge first, while it runs and converts.
    /// </summary>
    [JsonPropertyName("first_charge_estimate")]
    public FirstChargeEstimate? FirstChargeEstimate { get; init; }

    /// <summary>
    /// Whether the subscription has a payment method it is charged or invoiced with.
    /// </summary>
    [JsonPropertyName("has_payment_method")]
    public bool? HasPaymentMethod { get; init; }

    /// <summary>
    /// What a converting end does if the subscription is charged automatically and has no
    /// payment method then.
    /// </summary>
    [JsonPropertyName("missing_payment_method")]
    public TrialMissingPaymentMethod? MissingPaymentMethod { get; init; }

    /// <summary>
    /// The offer it came from.
    /// </summary>
    [JsonPropertyName("offer")]
    public OfferRef? Offer { get; init; }

    /// <summary>
    /// Its first day.
    /// </summary>
    [JsonPropertyName("start_date")]
    public required DateOnly StartDate { get; init; }

    /// <summary>
    /// Where it stands.
    /// </summary>
    [JsonPropertyName("status")]
    public required TrialStatus Status { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(SubscriptionTrial? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AtEnd, other.AtEnd)
        && global::Meteroid.Equality.Equal(BillingStartDate, other.BillingStartDate)
        && global::Meteroid.Equality.Equal(Days, other.Days)
        && global::Meteroid.Equality.Equal(EndDate, other.EndDate)
        && global::Meteroid.Equality.Equal(EndedAt, other.EndedAt)
        && global::Meteroid.Equality.Equal(EntitlementsFrom, other.EntitlementsFrom)
        && global::Meteroid.Equality.Equal(FirstChargeEstimate, other.FirstChargeEstimate)
        && global::Meteroid.Equality.Equal(HasPaymentMethod, other.HasPaymentMethod)
        && global::Meteroid.Equality.Equal(MissingPaymentMethod, other.MissingPaymentMethod)
        && global::Meteroid.Equality.Equal(Offer, other.Offer)
        && global::Meteroid.Equality.Equal(StartDate, other.StartDate)
        && global::Meteroid.Equality.Equal(Status, other.Status)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AtEnd));
        hash.Add(global::Meteroid.Equality.Hash(BillingStartDate));
        hash.Add(global::Meteroid.Equality.Hash(Days));
        hash.Add(global::Meteroid.Equality.Hash(EndDate));
        hash.Add(global::Meteroid.Equality.Hash(EndedAt));
        hash.Add(global::Meteroid.Equality.Hash(EntitlementsFrom));
        hash.Add(global::Meteroid.Equality.Hash(FirstChargeEstimate));
        hash.Add(global::Meteroid.Equality.Hash(HasPaymentMethod));
        hash.Add(global::Meteroid.Equality.Hash(MissingPaymentMethod));
        hash.Add(global::Meteroid.Equality.Hash(Offer));
        hash.Add(global::Meteroid.Equality.Hash(StartDate));
        hash.Add(global::Meteroid.Equality.Hash(Status));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

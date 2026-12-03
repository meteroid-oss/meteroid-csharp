// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>The <c>TrialEndingWebhookEvent</c> object.</summary>
public sealed partial record TrialEndingWebhookEvent
{
    /// <summary>
    /// When billing starts, the trial converting at its end; absent when its end cancels the
    /// subscription or waits for a decision.
    /// </summary>
    [JsonPropertyName("billing_starts_on")]
    public DateOnly? BillingStartsOn { get; init; }

    /// <summary>The <c>customer_id</c> property.</summary>
    [JsonPropertyName("customer_id")]
    public required string CustomerId { get; init; }

    /// <summary>
    /// Whether the trial billed nothing: always for a trial started now.
    /// </summary>
    [JsonPropertyName("free")]
    public required bool Free { get; init; }

    /// <summary>
    /// Whether the subscription has a payment method it is charged or invoiced with.
    /// </summary>
    [JsonPropertyName("has_payment_method")]
    public bool? HasPaymentMethod { get; init; }

    /// <summary>The <c>subscription_id</c> property.</summary>
    [JsonPropertyName("subscription_id")]
    public required string SubscriptionId { get; init; }

    /// <summary>
    /// The trial's end, exclusive.
    /// </summary>
    [JsonPropertyName("trial_end")]
    public required DateOnly TrialEnd { get; init; }

    /// <summary>
    /// The trial offer it was redeemed from.
    /// </summary>
    [JsonPropertyName("trial_offer_id")]
    public string? TrialOfferId { get; init; }

    /// <summary>The <c>id</c> property.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>The <c>timestamp</c> property.</summary>
    [JsonPropertyName("timestamp")]
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>The <c>type</c> property.</summary>
    [JsonPropertyName("type")]
    public required EventType Type { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(TrialEndingWebhookEvent? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(BillingStartsOn, other.BillingStartsOn)
        && global::Meteroid.Equality.Equal(CustomerId, other.CustomerId)
        && global::Meteroid.Equality.Equal(Free, other.Free)
        && global::Meteroid.Equality.Equal(HasPaymentMethod, other.HasPaymentMethod)
        && global::Meteroid.Equality.Equal(SubscriptionId, other.SubscriptionId)
        && global::Meteroid.Equality.Equal(TrialEnd, other.TrialEnd)
        && global::Meteroid.Equality.Equal(TrialOfferId, other.TrialOfferId)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(Timestamp, other.Timestamp)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(BillingStartsOn));
        hash.Add(global::Meteroid.Equality.Hash(CustomerId));
        hash.Add(global::Meteroid.Equality.Hash(Free));
        hash.Add(global::Meteroid.Equality.Hash(HasPaymentMethod));
        hash.Add(global::Meteroid.Equality.Hash(SubscriptionId));
        hash.Add(global::Meteroid.Equality.Hash(TrialEnd));
        hash.Add(global::Meteroid.Equality.Hash(TrialOfferId));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(Timestamp));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

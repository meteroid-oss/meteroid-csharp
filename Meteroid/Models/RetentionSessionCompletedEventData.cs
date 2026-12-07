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
/// A customer finished the portal cancel flow: kept by an offer, asking to be contacted, or
/// cancelled.
/// </summary>
public sealed partial record RetentionSessionCompletedEventData
{
    /// <summary>The <c>comment</c> property.</summary>
    [JsonPropertyName("comment")]
    public string? Comment { get; init; }

    /// <summary>The <c>completed_at</c> property.</summary>
    [JsonPropertyName("completed_at")]
    public required DateTimeOffset CompletedAt { get; init; }

    /// <summary>The <c>customer</c> property.</summary>
    [JsonPropertyName("customer")]
    public required CustomerRef Customer { get; init; }

    /// <summary>
    /// When the accepted offer or the cancellation takes effect.
    /// </summary>
    [JsonPropertyName("effective_date")]
    public DateOnly? EffectiveDate { get; init; }

    /// <summary>The <c>outcome</c> property.</summary>
    [JsonPropertyName("outcome")]
    public required RetentionOutcome Outcome { get; init; }

    /// <summary>
    /// The reason the customer picked.
    /// </summary>
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    /// <summary>
    /// The cancel flow's offer accepted, or the one declined before cancelling.
    /// </summary>
    [JsonPropertyName("retention_offer")]
    public RetentionOffer? RetentionOffer { get; init; }

    /// <summary>
    /// The cancel flow's session.
    /// </summary>
    [JsonPropertyName("session")]
    public required string Session { get; init; }

    /// <summary>
    /// The subscription, as <c>GET /subscriptions/{id}</c> reads it.
    /// </summary>
    [JsonPropertyName("subscription")]
    public required Subscription Subscription { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(RetentionSessionCompletedEventData? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Comment, other.Comment)
        && global::Meteroid.Equality.Equal(CompletedAt, other.CompletedAt)
        && global::Meteroid.Equality.Equal(Customer, other.Customer)
        && global::Meteroid.Equality.Equal(EffectiveDate, other.EffectiveDate)
        && global::Meteroid.Equality.Equal(Outcome, other.Outcome)
        && global::Meteroid.Equality.Equal(Reason, other.Reason)
        && global::Meteroid.Equality.Equal(RetentionOffer, other.RetentionOffer)
        && global::Meteroid.Equality.Equal(Session, other.Session)
        && global::Meteroid.Equality.Equal(Subscription, other.Subscription)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Comment));
        hash.Add(global::Meteroid.Equality.Hash(CompletedAt));
        hash.Add(global::Meteroid.Equality.Hash(Customer));
        hash.Add(global::Meteroid.Equality.Hash(EffectiveDate));
        hash.Add(global::Meteroid.Equality.Hash(Outcome));
        hash.Add(global::Meteroid.Equality.Hash(Reason));
        hash.Add(global::Meteroid.Equality.Hash(RetentionOffer));
        hash.Add(global::Meteroid.Equality.Hash(Session));
        hash.Add(global::Meteroid.Equality.Hash(Subscription));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

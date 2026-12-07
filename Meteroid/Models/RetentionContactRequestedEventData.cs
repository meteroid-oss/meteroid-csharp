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
/// A customer in the portal cancel flow asked to be contacted instead of cancelling: the
/// subscription is kept.
/// </summary>
public sealed partial record RetentionContactRequestedEventData
{
    /// <summary>The <c>comment</c> property.</summary>
    [JsonPropertyName("comment")]
    public string? Comment { get; init; }

    /// <summary>The <c>customer</c> property.</summary>
    [JsonPropertyName("customer")]
    public required CustomerRef Customer { get; init; }

    /// <summary>
    /// The subscription's monthly recurring revenue when the contact was requested.
    /// </summary>
    [JsonPropertyName("mrr")]
    public required Money Mrr { get; init; }

    /// <summary>
    /// The reason the customer picked.
    /// </summary>
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    /// <summary>The <c>requested_at</c> property.</summary>
    [JsonPropertyName("requested_at")]
    public required DateTimeOffset RequestedAt { get; init; }

    /// <summary>
    /// The contact offer the customer took, as shown.
    /// </summary>
    [JsonPropertyName("retention_offer")]
    public required RetentionOffer RetentionOffer { get; init; }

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
    public bool Equals(RetentionContactRequestedEventData? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Comment, other.Comment)
        && global::Meteroid.Equality.Equal(Customer, other.Customer)
        && global::Meteroid.Equality.Equal(Mrr, other.Mrr)
        && global::Meteroid.Equality.Equal(Reason, other.Reason)
        && global::Meteroid.Equality.Equal(RequestedAt, other.RequestedAt)
        && global::Meteroid.Equality.Equal(RetentionOffer, other.RetentionOffer)
        && global::Meteroid.Equality.Equal(Session, other.Session)
        && global::Meteroid.Equality.Equal(Subscription, other.Subscription)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Comment));
        hash.Add(global::Meteroid.Equality.Hash(Customer));
        hash.Add(global::Meteroid.Equality.Hash(Mrr));
        hash.Add(global::Meteroid.Equality.Hash(Reason));
        hash.Add(global::Meteroid.Equality.Hash(RequestedAt));
        hash.Add(global::Meteroid.Equality.Hash(RetentionOffer));
        hash.Add(global::Meteroid.Equality.Hash(Session));
        hash.Add(global::Meteroid.Equality.Hash(Subscription));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

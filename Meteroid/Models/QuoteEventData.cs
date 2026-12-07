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
/// A quote's event: what it observed beside the quote as it reads when the event is processed.
/// A quote gone by then is named by its id and customer alone.
/// </summary>
public sealed partial record QuoteEventData
{
    /// <summary>
    /// Values of the tenant's quote properties, by key.
    /// </summary>
    [JsonPropertyName("custom_properties")]
    public IReadOnlyDictionary<string, JsonNode>? CustomProperties { get; init; }

    /// <summary>The <c>customer</c> property.</summary>
    [JsonPropertyName("customer")]
    public required CustomerRef Customer { get; init; }

    /// <summary>The <c>hubspot_deal_id</c> property.</summary>
    [JsonPropertyName("hubspot_deal_id")]
    public string? HubspotDealId { get; init; }

    /// <summary>The <c>number</c> property.</summary>
    [JsonPropertyName("number")]
    public string? Number { get; init; }

    /// <summary>
    /// The quote's id.
    /// </summary>
    [JsonPropertyName("quote")]
    public required string Quote { get; init; }

    /// <summary>
    /// The decline's or the cancellation's reason, or why the conversion failed.
    /// </summary>
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    /// <summary>The <c>status</c> property.</summary>
    [JsonPropertyName("status")]
    public QuoteStatus? Status { get; init; }

    /// <summary>
    /// The subscription it created (<c>quote.converted</c>), or converted to.
    /// </summary>
    [JsonPropertyName("subscription")]
    public SubscriptionRef? Subscription { get; init; }

    /// <summary>The <c>totals</c> property.</summary>
    [JsonPropertyName("totals")]
    public QuoteTotals? Totals { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(QuoteEventData? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(CustomProperties, other.CustomProperties)
        && global::Meteroid.Equality.Equal(Customer, other.Customer)
        && global::Meteroid.Equality.Equal(HubspotDealId, other.HubspotDealId)
        && global::Meteroid.Equality.Equal(Number, other.Number)
        && global::Meteroid.Equality.Equal(Quote, other.Quote)
        && global::Meteroid.Equality.Equal(Reason, other.Reason)
        && global::Meteroid.Equality.Equal(Status, other.Status)
        && global::Meteroid.Equality.Equal(Subscription, other.Subscription)
        && global::Meteroid.Equality.Equal(Totals, other.Totals)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(CustomProperties));
        hash.Add(global::Meteroid.Equality.Hash(Customer));
        hash.Add(global::Meteroid.Equality.Hash(HubspotDealId));
        hash.Add(global::Meteroid.Equality.Hash(Number));
        hash.Add(global::Meteroid.Equality.Hash(Quote));
        hash.Add(global::Meteroid.Equality.Hash(Reason));
        hash.Add(global::Meteroid.Equality.Hash(Status));
        hash.Add(global::Meteroid.Equality.Hash(Subscription));
        hash.Add(global::Meteroid.Equality.Hash(Totals));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

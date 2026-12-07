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
/// The payload of <c>checkout_session.payment_kept_as_credit</c> in API v2's shape, sent to an endpoint whose <c>api_version</c> is <c>2026-12-04</c> or later; <c>data</c> is a <c>CheckoutPaymentKeptAsCreditEventData</c>.
/// </summary>
public sealed partial record CheckoutSessionPaymentKeptAsCreditEvent
{
    /// <summary>
    /// The version the payload is rendered at: the endpoint's <c>api_version</c> when the event was processed.
    /// </summary>
    [JsonPropertyName("api_version")]
    public required string ApiVersion { get; init; }

    /// <summary>
    /// When the event was recorded.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>The <c>data</c> property.</summary>
    [JsonPropertyName("data")]
    public required CheckoutPaymentKeptAsCreditEventData Data { get; init; }

    /// <summary>
    /// The event's id, also its <c>webhook-id</c> header: the same on every retry and to every endpoint.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    /// The event type, which tells the payloads of <c>WebhookEvent</c> apart.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = "checkout_session.payment_kept_as_credit";

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CheckoutSessionPaymentKeptAsCreditEvent? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(ApiVersion, other.ApiVersion)
        && global::Meteroid.Equality.Equal(CreatedAt, other.CreatedAt)
        && global::Meteroid.Equality.Equal(Data, other.Data)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(ApiVersion));
        hash.Add(global::Meteroid.Equality.Hash(CreatedAt));
        hash.Add(global::Meteroid.Equality.Hash(Data));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

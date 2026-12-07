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
/// One event queued for one endpoint.
/// </summary>
public sealed partial record WebhookDelivery
{
    /// <summary>
    /// Attempts made so far, the resends' included.
    /// </summary>
    [JsonPropertyName("attempts")]
    public required int Attempts { get; init; }

    /// <summary>
    /// When it ended: succeeded, failed or cancelled.
    /// </summary>
    [JsonPropertyName("completed_at")]
    public DateTimeOffset? CompletedAt { get; init; }

    /// <summary>
    /// When it was queued.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The endpoint it is sent to.
    /// </summary>
    [JsonPropertyName("endpoint")]
    public required string Endpoint { get; init; }

    /// <summary>
    /// The event delivered: its payload's <c>id</c>.
    /// </summary>
    [JsonPropertyName("event")]
    public required string Event { get; init; }

    /// <summary>
    /// Its payload's <c>type</c>.
    /// </summary>
    [JsonPropertyName("event_type")]
    public required string EventType { get; init; }

    /// <summary>
    /// The delivery's id, <c>whd_…</c>: the one <c>POST /webhooks/deliveries/{id}/resend</c> takes.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    /// Why the last attempt failed, when it did.
    /// </summary>
    [JsonPropertyName("last_error")]
    public string? LastError { get; init; }

    /// <summary>
    /// The HTTP status of the last answer.
    /// </summary>
    [JsonPropertyName("last_response_status")]
    public int? LastResponseStatus { get; init; }

    /// <summary>
    /// Made by a resend or a test event.
    /// </summary>
    [JsonPropertyName("manual")]
    public required bool Manual { get; init; }

    /// <summary>
    /// When the next attempt is due; absent once the delivery ended.
    /// </summary>
    [JsonPropertyName("next_attempt_at")]
    public DateTimeOffset? NextAttemptAt { get; init; }

    /// <summary>
    /// Where it is in its retry cycle.
    /// </summary>
    [JsonPropertyName("status")]
    public required DeliveryStatus Status { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(WebhookDelivery? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Attempts, other.Attempts)
        && global::Meteroid.Equality.Equal(CompletedAt, other.CompletedAt)
        && global::Meteroid.Equality.Equal(CreatedAt, other.CreatedAt)
        && global::Meteroid.Equality.Equal(Endpoint, other.Endpoint)
        && global::Meteroid.Equality.Equal(Event, other.Event)
        && global::Meteroid.Equality.Equal(EventType, other.EventType)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(LastError, other.LastError)
        && global::Meteroid.Equality.Equal(LastResponseStatus, other.LastResponseStatus)
        && global::Meteroid.Equality.Equal(Manual, other.Manual)
        && global::Meteroid.Equality.Equal(NextAttemptAt, other.NextAttemptAt)
        && global::Meteroid.Equality.Equal(Status, other.Status)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Attempts));
        hash.Add(global::Meteroid.Equality.Hash(CompletedAt));
        hash.Add(global::Meteroid.Equality.Hash(CreatedAt));
        hash.Add(global::Meteroid.Equality.Hash(Endpoint));
        hash.Add(global::Meteroid.Equality.Hash(Event));
        hash.Add(global::Meteroid.Equality.Hash(EventType));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(LastError));
        hash.Add(global::Meteroid.Equality.Hash(LastResponseStatus));
        hash.Add(global::Meteroid.Equality.Hash(Manual));
        hash.Add(global::Meteroid.Equality.Hash(NextAttemptAt));
        hash.Add(global::Meteroid.Equality.Hash(Status));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

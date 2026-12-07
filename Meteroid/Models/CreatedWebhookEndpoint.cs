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
/// The endpoint created, with its signing secret: read it again with <c>GET …/secret</c>.
/// </summary>
public sealed partial record CreatedWebhookEndpoint
{
    /// <summary>
    /// The API version its payloads are rendered at: the <c>Meteroid-Version</c> it was created at,
    /// or the one a patch set: v2's envelopes, whose <c>data</c> reads as the resource's v2 GET.
    /// Absent on an endpoint created through v1 (or the dashboard before it pinned versions),
    /// which keeps v1's payloads. A pinned endpoint never changes shape: only a patch moves it.
    /// </summary>
    [JsonPropertyName("api_version")]
    public string? ApiVersion { get; init; }

    /// <summary>
    /// Archived (<c>POST …/archive</c>): it receives nothing more, and is read only in that answer.
    /// </summary>
    [JsonPropertyName("archived")]
    public required bool Archived { get; init; }

    /// <summary>
    /// When it was archived; absent on a live endpoint.
    /// </summary>
    [JsonPropertyName("archived_at")]
    public DateTimeOffset? ArchivedAt { get; init; }

    /// <summary>
    /// Failures since the last success; 0 again on any 2xx.
    /// </summary>
    [JsonPropertyName("consecutive_failures")]
    public required int ConsecutiveFailures { get; init; }

    /// <summary>
    /// When it was created.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// What the endpoint is for, as the tenant wrote it.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// A disabled endpoint receives nothing: its deliveries are cancelled.
    /// </summary>
    [JsonPropertyName("disabled")]
    public required bool Disabled { get; init; }

    /// <summary>
    /// Why it is disabled; absent while it is enabled.
    /// </summary>
    [JsonPropertyName("disabled_reason")]
    public DisabledReason? DisabledReason { get; init; }

    /// <summary>
    /// The event types it receives, as a payload's <c>type</c> names them (<c>invoice.paid</c>). Empty:
    /// every event type of its <c>api_version</c> but the beta ones, sent only to endpoints naming
    /// them; with no <c>api_version</c> (API v1's payloads), API v1's event types.
    /// </summary>
    [JsonPropertyName("event_types")]
    public required IReadOnlyList<EventType> EventTypes { get; init; }

    /// <summary>
    /// The headers sent with every delivery, beside the signature's.
    /// </summary>
    [JsonPropertyName("headers")]
    public required IReadOnlyList<WebhookHeader> Headers { get; init; }

    /// <summary>
    /// The endpoint's id, <c>whe_…</c>.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    /// When a delivery to it last failed.
    /// </summary>
    [JsonPropertyName("last_failure_at")]
    public DateTimeOffset? LastFailureAt { get; init; }

    /// <summary>
    /// When it last answered a delivery with a 2xx.
    /// </summary>
    [JsonPropertyName("last_success_at")]
    public DateTimeOffset? LastSuccessAt { get; init; }

    /// <summary>
    /// Deliveries in flight at once, at most; set from the tenant's environment.
    /// </summary>
    [JsonPropertyName("max_in_flight")]
    public required int MaxInFlight { get; init; }

    /// <summary>
    /// A sensitive header waits for its value: the endpoint cannot be enabled before.
    /// </summary>
    [JsonPropertyName("needs_setup")]
    public required bool NeedsSetup { get; init; }

    /// <summary>
    /// Unreachable several times in a row: nothing is sent before then, then one delivery at a
    /// time until it answers.
    /// </summary>
    [JsonPropertyName("paused_until")]
    public DateTimeOffset? PausedUntil { get; init; }

    /// <summary>
    /// Deliveries started per second, at most.
    /// </summary>
    [JsonPropertyName("rate_limit_per_sec")]
    public int? RateLimitPerSec { get; init; }

    /// <summary>
    /// When it last changed; absent if it never did.
    /// </summary>
    [JsonPropertyName("updated_at")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// The HTTPS URL deliveries are POSTed to.
    /// </summary>
    [JsonPropertyName("url")]
    public required string Url { get; init; }

    /// <summary>
    /// The signing secret, <c>whsec_</c> and the base64 of 24 random bytes, as <c>WebhookSecret</c>'s.
    /// </summary>
    [JsonPropertyName("secret")]
    public required string Secret { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CreatedWebhookEndpoint? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(ApiVersion, other.ApiVersion)
        && global::Meteroid.Equality.Equal(Archived, other.Archived)
        && global::Meteroid.Equality.Equal(ArchivedAt, other.ArchivedAt)
        && global::Meteroid.Equality.Equal(ConsecutiveFailures, other.ConsecutiveFailures)
        && global::Meteroid.Equality.Equal(CreatedAt, other.CreatedAt)
        && global::Meteroid.Equality.Equal(Description, other.Description)
        && global::Meteroid.Equality.Equal(Disabled, other.Disabled)
        && global::Meteroid.Equality.Equal(DisabledReason, other.DisabledReason)
        && global::Meteroid.Equality.Equal(EventTypes, other.EventTypes)
        && global::Meteroid.Equality.Equal(Headers, other.Headers)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(LastFailureAt, other.LastFailureAt)
        && global::Meteroid.Equality.Equal(LastSuccessAt, other.LastSuccessAt)
        && global::Meteroid.Equality.Equal(MaxInFlight, other.MaxInFlight)
        && global::Meteroid.Equality.Equal(NeedsSetup, other.NeedsSetup)
        && global::Meteroid.Equality.Equal(PausedUntil, other.PausedUntil)
        && global::Meteroid.Equality.Equal(RateLimitPerSec, other.RateLimitPerSec)
        && global::Meteroid.Equality.Equal(UpdatedAt, other.UpdatedAt)
        && global::Meteroid.Equality.Equal(Url, other.Url)
        && global::Meteroid.Equality.Equal(Secret, other.Secret)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(ApiVersion));
        hash.Add(global::Meteroid.Equality.Hash(Archived));
        hash.Add(global::Meteroid.Equality.Hash(ArchivedAt));
        hash.Add(global::Meteroid.Equality.Hash(ConsecutiveFailures));
        hash.Add(global::Meteroid.Equality.Hash(CreatedAt));
        hash.Add(global::Meteroid.Equality.Hash(Description));
        hash.Add(global::Meteroid.Equality.Hash(Disabled));
        hash.Add(global::Meteroid.Equality.Hash(DisabledReason));
        hash.Add(global::Meteroid.Equality.Hash(EventTypes));
        hash.Add(global::Meteroid.Equality.Hash(Headers));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(LastFailureAt));
        hash.Add(global::Meteroid.Equality.Hash(LastSuccessAt));
        hash.Add(global::Meteroid.Equality.Hash(MaxInFlight));
        hash.Add(global::Meteroid.Equality.Hash(NeedsSetup));
        hash.Add(global::Meteroid.Equality.Hash(PausedUntil));
        hash.Add(global::Meteroid.Equality.Hash(RateLimitPerSec));
        hash.Add(global::Meteroid.Equality.Hash(UpdatedAt));
        hash.Add(global::Meteroid.Equality.Hash(Url));
        hash.Add(global::Meteroid.Equality.Hash(Secret));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

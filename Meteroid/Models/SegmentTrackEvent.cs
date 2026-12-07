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
/// A Segment <c>track</c> event; any other field Segment sends is ignored.
/// </summary>
public sealed partial record SegmentTrackEvent
{
    /// <summary>
    /// Segment's context: only its <c>groupId</c> is read.
    /// </summary>
    [JsonPropertyName("context")]
    public SegmentContext? Context { get; init; }

    /// <summary>
    /// The event's name, as written in Segment: the event code metrics read.
    /// </summary>
    [JsonPropertyName("event")]
    public required string Event { get; init; }

    /// <summary>
    /// A group id mapped to the top level, read before <c>context.groupId</c>.
    /// </summary>
    [JsonPropertyName("groupId")]
    public string? GroupId { get; init; }

    /// <summary>
    /// Segment's id of the message: the event's <c>event_id</c>, so Segment's retries count once.
    /// </summary>
    [JsonPropertyName("messageId")]
    public required string MessageId { get; init; }

    /// <summary>
    /// Nested objects are flattened to dotted keys (<c>plan.tier</c>), arrays kept as JSON text, nulls
    /// dropped.
    /// </summary>
    [JsonPropertyName("properties")]
    public IReadOnlyDictionary<string, JsonNode>? Properties { get; init; }

    /// <summary>
    /// RFC 3339; the time it is received when left out.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public string? Timestamp { get; init; }

    /// <summary>
    /// <c>track</c>, when sent.
    /// </summary>
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// The user: the customer's alias with <c>customer=user</c>.
    /// </summary>
    [JsonPropertyName("userId")]
    public string? UserId { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(SegmentTrackEvent? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Context, other.Context)
        && global::Meteroid.Equality.Equal(Event, other.Event)
        && global::Meteroid.Equality.Equal(GroupId, other.GroupId)
        && global::Meteroid.Equality.Equal(MessageId, other.MessageId)
        && global::Meteroid.Equality.Equal(Properties, other.Properties)
        && global::Meteroid.Equality.Equal(Timestamp, other.Timestamp)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(UserId, other.UserId)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Context));
        hash.Add(global::Meteroid.Equality.Hash(Event));
        hash.Add(global::Meteroid.Equality.Hash(GroupId));
        hash.Add(global::Meteroid.Equality.Hash(MessageId));
        hash.Add(global::Meteroid.Equality.Hash(Properties));
        hash.Add(global::Meteroid.Equality.Hash(Timestamp));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(UserId));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

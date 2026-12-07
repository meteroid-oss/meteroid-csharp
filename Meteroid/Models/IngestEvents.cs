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
/// Events to ingest, 1 to 500 (the body 1 MB at most).
/// </summary>
public sealed partial record IngestEvents
{
    /// <summary>
    /// Accept timestamps up to 13 months in the past, not 24 hours. <c>false</c> by default.
    /// </summary>
    [JsonPropertyName("allow_backfilling")]
    public bool? AllowBackfilling { get; init; }

    /// <summary>
    /// Ingest the accepted events of a batch some events are rejected from, and answer which
    /// were. <c>false</c> by default: one rejected event refuses the whole batch (<c>422</c>).
    /// </summary>
    [JsonPropertyName("allow_partial_failures")]
    public bool? AllowPartialFailures { get; init; }

    /// <summary>
    /// The events, 1 to 500.
    /// </summary>
    [JsonPropertyName("events")]
    public required IReadOnlyList<IngestEvent> Events { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(IngestEvents? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AllowBackfilling, other.AllowBackfilling)
        && global::Meteroid.Equality.Equal(AllowPartialFailures, other.AllowPartialFailures)
        && global::Meteroid.Equality.Equal(Events, other.Events)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AllowBackfilling));
        hash.Add(global::Meteroid.Equality.Hash(AllowPartialFailures));
        hash.Add(global::Meteroid.Equality.Hash(Events));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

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
/// What became of a batch: every event not in <c>rejected</c> is accepted.
/// </summary>
public sealed partial record IngestEventsResult
{
    /// <summary>
    /// How many events were accepted. A copy of an event already received counts: it is
    /// ignored when stored.
    /// </summary>
    [JsonPropertyName("accepted")]
    public required long Accepted { get; init; }

    /// <summary>
    /// The events rejected, in the batch's order; empty when none is.
    /// </summary>
    [JsonPropertyName("rejected")]
    public required IReadOnlyList<IngestRejection> Rejected { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(IngestEventsResult? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Accepted, other.Accepted)
        && global::Meteroid.Equality.Equal(Rejected, other.Rejected)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Accepted));
        hash.Add(global::Meteroid.Equality.Hash(Rejected));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

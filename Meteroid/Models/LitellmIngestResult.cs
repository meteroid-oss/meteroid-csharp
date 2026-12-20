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
/// What became of a batch of LiteLLM logging payloads.
/// </summary>
public sealed partial record LitellmIngestResult
{
    /// <summary>
    /// The calls billed, each one event per token class with tokens.
    /// </summary>
    [JsonPropertyName("calls")]
    public required long Calls { get; init; }

    /// <summary>
    /// The events accepted. A copy of an event already received counts: it is ignored when
    /// stored.
    /// </summary>
    [JsonPropertyName("events")]
    public required long Events { get; init; }

    /// <summary>
    /// Payloads with nothing to bill: failed calls, calls LiteLLM answered from its cache, and
    /// calls with no tokens, units or cost.
    /// </summary>
    [JsonPropertyName("ignored")]
    public required long Ignored { get; init; }

    /// <summary>The <c>rejected</c> property.</summary>
    [JsonPropertyName("rejected")]
    public required IReadOnlyList<LitellmRejection> Rejected { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(LitellmIngestResult? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Calls, other.Calls)
        && global::Meteroid.Equality.Equal(Events, other.Events)
        && global::Meteroid.Equality.Equal(Ignored, other.Ignored)
        && global::Meteroid.Equality.Equal(Rejected, other.Rejected)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Calls));
        hash.Add(global::Meteroid.Equality.Hash(Events));
        hash.Add(global::Meteroid.Equality.Hash(Ignored));
        hash.Add(global::Meteroid.Equality.Hash(Rejected));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

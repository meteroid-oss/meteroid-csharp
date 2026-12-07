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
/// One change of a rate card, from its activity.
/// </summary>
public sealed partial record RateCardChange
{
    /// <summary>The <c>actor</c> property.</summary>
    [JsonPropertyName("actor")]
    public required ChangeActor Actor { get; init; }

    /// <summary>
    /// The day a batch takes effect.
    /// </summary>
    [JsonPropertyName("effective_from")]
    public DateOnly? EffectiveFrom { get; init; }

    /// <summary>The <c>id</c> property.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>The <c>kind</c> property.</summary>
    [JsonPropertyName("kind")]
    public required RateCardChangeKind Kind { get; init; }

    /// <summary>The <c>occurred_at</c> property.</summary>
    [JsonPropertyName("occurred_at")]
    public required DateTimeOffset OccurredAt { get; init; }

    /// <summary>
    /// What a batch changed.
    /// </summary>
    [JsonPropertyName("rates")]
    public IReadOnlyList<RateChange>? Rates { get; init; }

    /// <summary>
    /// Scheduled rates a batch withdrew before their day.
    /// </summary>
    [JsonPropertyName("withdrawn")]
    public IReadOnlyList<Rate>? Withdrawn { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(RateCardChange? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Actor, other.Actor)
        && global::Meteroid.Equality.Equal(EffectiveFrom, other.EffectiveFrom)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(Kind, other.Kind)
        && global::Meteroid.Equality.Equal(OccurredAt, other.OccurredAt)
        && global::Meteroid.Equality.Equal(Rates, other.Rates)
        && global::Meteroid.Equality.Equal(Withdrawn, other.Withdrawn)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Actor));
        hash.Add(global::Meteroid.Equality.Hash(EffectiveFrom));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(Kind));
        hash.Add(global::Meteroid.Equality.Hash(OccurredAt));
        hash.Add(global::Meteroid.Equality.Hash(Rates));
        hash.Add(global::Meteroid.Equality.Hash(Withdrawn));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

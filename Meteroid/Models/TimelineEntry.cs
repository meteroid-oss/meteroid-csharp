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
/// An entry of the timeline a change rewrites, and what the change does to it.
/// </summary>
public sealed partial record TimelineEntry
{
    /// <summary>The <c>date</c> property.</summary>
    [JsonPropertyName("date")]
    public required DateOnly Date { get; init; }

    /// <summary>
    /// The inactive terms, or why it was dropped.
    /// </summary>
    [JsonPropertyName("details")]
    public IReadOnlyList<string>? Details { get; init; }

    /// <summary>The <c>effect</c> property.</summary>
    [JsonPropertyName("effect")]
    public required TimelineChangeEffect Effect { get; init; }

    /// <summary>The <c>label</c> property.</summary>
    [JsonPropertyName("label")]
    public required string Label { get; init; }

    /// <summary>The <c>owner_id</c> property.</summary>
    [JsonPropertyName("owner_id")]
    public string? OwnerId { get; init; }

    /// <summary>The <c>owner_type</c> property.</summary>
    [JsonPropertyName("owner_type")]
    public required TimelineOwnerType OwnerType { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(TimelineEntry? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Date, other.Date)
        && global::Meteroid.Equality.Equal(Details, other.Details)
        && global::Meteroid.Equality.Equal(Effect, other.Effect)
        && global::Meteroid.Equality.Equal(Label, other.Label)
        && global::Meteroid.Equality.Equal(OwnerId, other.OwnerId)
        && global::Meteroid.Equality.Equal(OwnerType, other.OwnerType)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Date));
        hash.Add(global::Meteroid.Equality.Hash(Details));
        hash.Add(global::Meteroid.Equality.Hash(Effect));
        hash.Add(global::Meteroid.Equality.Hash(Label));
        hash.Add(global::Meteroid.Equality.Hash(OwnerId));
        hash.Add(global::Meteroid.Equality.Hash(OwnerType));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

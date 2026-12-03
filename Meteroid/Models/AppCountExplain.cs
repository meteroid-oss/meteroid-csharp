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
/// A limit counted by your app, per path: the exact count, the last set, and the adds since.
/// </summary>
public sealed partial record AppCountExplain
{
    /// <summary>The <c>adds_since</c> property.</summary>
    [JsonPropertyName("adds_since")]
    public required long AddsSince { get; init; }

    /// <summary>The <c>adds_sum</c> property.</summary>
    [JsonPropertyName("adds_sum")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public required decimal AddsSum { get; init; }

    /// <summary>The <c>count</c> property.</summary>
    [JsonPropertyName("count")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public required decimal Count { get; init; }

    /// <summary>The <c>last_add_at</c> property.</summary>
    [JsonPropertyName("last_add_at")]
    public DateTimeOffset? LastAddAt { get; init; }

    /// <summary>The <c>last_set_at</c> property.</summary>
    [JsonPropertyName("last_set_at")]
    public DateTimeOffset? LastSetAt { get; init; }

    /// <summary>The <c>last_set_key</c> property.</summary>
    [JsonPropertyName("last_set_key")]
    public string? LastSetKey { get; init; }

    /// <summary>The <c>last_set_value</c> property.</summary>
    [JsonPropertyName("last_set_value")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? LastSetValue { get; init; }

    /// <summary>The <c>path</c> property.</summary>
    [JsonPropertyName("path")]
    public required string Path { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(AppCountExplain? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AddsSince, other.AddsSince)
        && global::Meteroid.Equality.Equal(AddsSum, other.AddsSum)
        && global::Meteroid.Equality.Equal(Count, other.Count)
        && global::Meteroid.Equality.Equal(LastAddAt, other.LastAddAt)
        && global::Meteroid.Equality.Equal(LastSetAt, other.LastSetAt)
        && global::Meteroid.Equality.Equal(LastSetKey, other.LastSetKey)
        && global::Meteroid.Equality.Equal(LastSetValue, other.LastSetValue)
        && global::Meteroid.Equality.Equal(Path, other.Path)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AddsSince));
        hash.Add(global::Meteroid.Equality.Hash(AddsSum));
        hash.Add(global::Meteroid.Equality.Hash(Count));
        hash.Add(global::Meteroid.Equality.Hash(LastAddAt));
        hash.Add(global::Meteroid.Equality.Hash(LastSetAt));
        hash.Add(global::Meteroid.Equality.Hash(LastSetKey));
        hash.Add(global::Meteroid.Equality.Hash(LastSetValue));
        hash.Add(global::Meteroid.Equality.Hash(Path));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

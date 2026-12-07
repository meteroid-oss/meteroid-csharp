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
/// A page of <c>CustomPropertyDefinition</c> items, by cursor: pass <c>next_cursor</c> as <c>after</c> for the next.
/// </summary>
public sealed partial record CustomPropertyDefinitionList
{
    /// <summary>
    /// The items of the page, in the list's order.
    /// </summary>
    [JsonPropertyName("data")]
    public required IReadOnlyList<CustomPropertyDefinition> Data { get; init; }

    /// <summary>
    /// Whether another page follows: <c>next_cursor</c> is set when it does.
    /// </summary>
    [JsonPropertyName("has_more")]
    public required bool HasMore { get; init; }

    /// <summary>
    /// Pass it as <c>after</c> for the next page; null on the last.
    /// </summary>
    [JsonPropertyName("next_cursor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public required string? NextCursor { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CustomPropertyDefinitionList? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Data, other.Data)
        && global::Meteroid.Equality.Equal(HasMore, other.HasMore)
        && global::Meteroid.Equality.Equal(NextCursor, other.NextCursor)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Data));
        hash.Add(global::Meteroid.Equality.Hash(HasMore));
        hash.Add(global::Meteroid.Equality.Hash(NextCursor));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

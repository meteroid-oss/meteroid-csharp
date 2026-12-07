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
/// Only the events whose <c>property</c> matches count. Filters are ANDed; a negation (<c>not_equal</c>,
/// <c>not_in</c>) leaves out an event without the property.
/// </summary>
public sealed partial record Filter
{
    /// <summary>The <c>op</c> property.</summary>
    [JsonPropertyName("op")]
    public required FilterOp Op { get; init; }

    /// <summary>
    /// The event property compared, not blank.
    /// </summary>
    [JsonPropertyName("property")]
    public required string Property { get; init; }

    /// <summary>
    /// The values compared with, one at least.
    /// </summary>
    [JsonPropertyName("values")]
    public required IReadOnlyList<string> Values { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(Filter? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Op, other.Op)
        && global::Meteroid.Equality.Equal(Property, other.Property)
        && global::Meteroid.Equality.Equal(Values, other.Values)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Op));
        hash.Add(global::Meteroid.Equality.Hash(Property));
        hash.Add(global::Meteroid.Equality.Hash(Values));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

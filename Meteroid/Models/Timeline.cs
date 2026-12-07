// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>The <c>Timeline</c> object.</summary>
public sealed partial record Timeline
{
    /// <summary>The <c>add_ons</c> property.</summary>
    [JsonPropertyName("add_ons")]
    public required IReadOnlyList<DatedAddOn> AddOns { get; init; }

    /// <summary>The <c>discounts</c> property.</summary>
    [JsonPropertyName("discounts")]
    public required IReadOnlyList<DatedDiscount> Discounts { get; init; }

    /// <summary>
    /// In order; a creation's phase at offset 0 included, from the billing start.
    /// </summary>
    [JsonPropertyName("phases")]
    public required IReadOnlyList<Phase> Phases { get; init; }

    /// <summary>The <c>projection</c> property.</summary>
    [JsonPropertyName("projection")]
    public required ProjectionOut Projection { get; init; }

    /// <summary>The <c>term</c> property.</summary>
    [JsonPropertyName("term")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public required Term? Term { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(Timeline? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AddOns, other.AddOns)
        && global::Meteroid.Equality.Equal(Discounts, other.Discounts)
        && global::Meteroid.Equality.Equal(Phases, other.Phases)
        && global::Meteroid.Equality.Equal(Projection, other.Projection)
        && global::Meteroid.Equality.Equal(Term, other.Term)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AddOns));
        hash.Add(global::Meteroid.Equality.Hash(Discounts));
        hash.Add(global::Meteroid.Equality.Hash(Phases));
        hash.Add(global::Meteroid.Equality.Hash(Projection));
        hash.Add(global::Meteroid.Equality.Hash(Term));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

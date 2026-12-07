// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>The <c>TimelineEdit</c> object.</summary>
public sealed partial record TimelineEdit
{
    /// <summary>
    /// How far the projection of a preview reads, 1 to 60 months; 12 by default.
    /// </summary>
    [JsonPropertyName("months")]
    public int? Months { get; init; }

    /// <summary>The <c>ops</c> property.</summary>
    [JsonPropertyName("ops")]
    public required IReadOnlyList<TimelineOp> Ops { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(TimelineEdit? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Months, other.Months)
        && global::Meteroid.Equality.Equal(Ops, other.Ops)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Months));
        hash.Add(global::Meteroid.Equality.Hash(Ops));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

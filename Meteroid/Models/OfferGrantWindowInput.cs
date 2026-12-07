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
/// When a grant applies, as written. A discount counts from <c>billing_start</c>, for <c>months</c> or
/// <c>forever</c>; credit from either, for <c>days</c>, <c>months</c> or <c>forever</c>; an entitlement from either,
/// for any duration; an add-on from <c>start</c>, <c>until_billing_starts</c> or for <c>months</c>.
/// </summary>
public sealed partial record OfferGrantWindowInput
{
    /// <summary>The <c>duration</c> property.</summary>
    [JsonPropertyName("duration")]
    public required DurationInput Duration { get; init; }

    /// <summary>The <c>from</c> property.</summary>
    [JsonPropertyName("from")]
    public required OfferGrantFrom From { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(OfferGrantWindowInput? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Duration, other.Duration)
        && global::Meteroid.Equality.Equal(From, other.From)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Duration));
        hash.Add(global::Meteroid.Equality.Hash(From));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

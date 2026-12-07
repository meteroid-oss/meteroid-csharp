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
/// The trial the subscription starts with: <c>days</c> free, with the features of <c>features_of</c>
/// (a plan, by code or id) when named.
/// </summary>
public sealed partial record QuoteTrial
{
    /// <summary>
    /// What its end does; <c>convert</c> when left out.
    /// </summary>
    [JsonPropertyName("at_end")]
    public QuoteTrialAtEnd? AtEnd { get; init; }

    /// <summary>
    /// 1 to 3650.
    /// </summary>
    [JsonPropertyName("days")]
    public required int Days { get; init; }

    /// <summary>The <c>features_of</c> property.</summary>
    [JsonPropertyName("features_of")]
    public string? FeaturesOf { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(QuoteTrial? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AtEnd, other.AtEnd)
        && global::Meteroid.Equality.Equal(Days, other.Days)
        && global::Meteroid.Equality.Equal(FeaturesOf, other.FeaturesOf)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AtEnd));
        hash.Add(global::Meteroid.Equality.Hash(Days));
        hash.Add(global::Meteroid.Equality.Hash(FeaturesOf));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

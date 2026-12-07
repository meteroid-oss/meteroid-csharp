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
/// A catalog offer in place of the plan's: refused when the customer already had it.
/// </summary>
public sealed partial record NamedOffer
{
    /// <summary>
    /// The offer, by code or id.
    /// </summary>
    [JsonPropertyName("offer")]
    public required string Offer { get; init; }

    /// <summary>
    /// <c>offer</c>: names this variant of <c>SubscriptionOfferInput</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = "offer";

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(NamedOffer? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Offer, other.Offer)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Offer));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

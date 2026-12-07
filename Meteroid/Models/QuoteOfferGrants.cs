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
/// What a quote's offer gives its subscription.
/// </summary>
public sealed partial record QuoteOfferGrants
{
    /// <summary>
    /// When they were frozen, as the quote was sent; absent on a draft, which reads the offer as
    /// it stands.
    /// </summary>
    [JsonPropertyName("frozen_at")]
    public DateTimeOffset? FrozenAt { get; init; }

    /// <summary>
    /// Its grants, in the quote's currency.
    /// </summary>
    [JsonPropertyName("grants")]
    public required IReadOnlyList<OfferGrant> Grants { get; init; }

    /// <summary>
    /// The offer given; absent when the plan has no start offer.
    /// </summary>
    [JsonPropertyName("offer")]
    public OfferRef? Offer { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(QuoteOfferGrants? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(FrozenAt, other.FrozenAt)
        && global::Meteroid.Equality.Equal(Grants, other.Grants)
        && global::Meteroid.Equality.Equal(Offer, other.Offer)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(FrozenAt));
        hash.Add(global::Meteroid.Equality.Hash(Grants));
        hash.Add(global::Meteroid.Equality.Hash(Offer));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

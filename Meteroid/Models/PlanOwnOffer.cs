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
/// The plan's own start offer, written: each of <c>trial</c>, <c>grants</c> and <c>eligibility</c> left out is
/// kept as it is (an eligibility alone keeps the grants and their ids). With neither a trial nor
/// a grant once written, the plan has no start offer. Shared with other plans, it is copied to
/// this one.
/// </summary>
public sealed partial record PlanOwnOffer
{
    /// <summary>
    /// Whom it is given once; <c>product_family</c> for a new start offer.
    /// </summary>
    [JsonPropertyName("eligibility")]
    public OfferEligibility? Eligibility { get; init; }

    /// <summary>
    /// Replaces its grants, 50 at most; <c>[]</c> removes them.
    /// </summary>
    [JsonPropertyName("grants")]
    public IReadOnlyList<OfferGrantInput>? Grants { get; init; }

    /// <summary>
    /// Its trial; <c>null</c> removes it.
    /// </summary>
    [JsonPropertyName("trial")]
    public OfferTrialInput? Trial { get; init; }

    /// <summary>
    /// <c>own</c>: names this variant of <c>PlanOfferInput</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = "own";

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(PlanOwnOffer? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Eligibility, other.Eligibility)
        && global::Meteroid.Equality.Equal(Grants, other.Grants)
        && global::Meteroid.Equality.Equal(Trial, other.Trial)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Eligibility));
        hash.Add(global::Meteroid.Equality.Hash(Grants));
        hash.Add(global::Meteroid.Equality.Hash(Trial));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

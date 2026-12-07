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
/// What a plan version's or an add-on's credit charges grant of a limit's credit unit. Read
/// only: the credits are written on the charges.
/// </summary>
public sealed partial record GrantedCredits
{
    /// <summary>
    /// Those granted once, on the subscription's first invoice; absent without one.
    /// </summary>
    [JsonPropertyName("once")]
    public GrantedCreditAmount? Once { get; init; }

    /// <summary>
    /// A plan version's, when the feature allows overage: one per currency its usage in the
    /// unit is priced in.
    /// </summary>
    [JsonPropertyName("overage_prices")]
    public IReadOnlyList<CreditOveragePrice>? OveragePrices { get; init; }

    /// <summary>
    /// Included credits and credit packs granted every billing period; absent without one.
    /// </summary>
    [JsonPropertyName("per_cycle")]
    public GrantedCreditAmount? PerCycle { get; init; }

    /// <summary>
    /// The credit unit, by code.
    /// </summary>
    [JsonPropertyName("unit")]
    public required string Unit { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(GrantedCredits? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Once, other.Once)
        && global::Meteroid.Equality.Equal(OveragePrices, other.OveragePrices)
        && global::Meteroid.Equality.Equal(PerCycle, other.PerCycle)
        && global::Meteroid.Equality.Equal(Unit, other.Unit)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Once));
        hash.Add(global::Meteroid.Equality.Hash(OveragePrices));
        hash.Add(global::Meteroid.Equality.Hash(PerCycle));
        hash.Add(global::Meteroid.Equality.Hash(Unit));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

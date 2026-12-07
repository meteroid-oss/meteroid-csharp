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
/// A card and what it rates, fixed once created; its rates are set with <c>PATCH …/rates</c>.
/// </summary>
public sealed partial record CreateRateCard
{
    /// <summary>
    /// Unique per tenant, immutable.
    /// </summary>
    [JsonPropertyName("code")]
    public required string Code { get; init; }

    /// <summary>
    /// The credit unit, by id, of a <c>credit_unit</c> card.
    /// </summary>
    [JsonPropertyName("credit_unit")]
    public string? CreditUnit { get; init; }

    /// <summary>The <c>denomination</c> property.</summary>
    [JsonPropertyName("denomination")]
    public DenominationInput? Denomination { get; init; }

    /// <summary>
    /// One to four distinct event properties.
    /// </summary>
    [JsonPropertyName("dimensions")]
    public required IReadOnlyList<string> Dimensions { get; init; }

    /// <summary>
    /// The metric rated, by code or id: one that adds up (a sum or a count).
    /// </summary>
    [JsonPropertyName("metric")]
    public required string Metric { get; init; }

    /// <summary>The <c>name</c> property.</summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// What usage no key matches does: <c>hold</c> (the default) keeps the invoice waiting until it
    /// is rated, <c>ignore</c> leaves it unbilled.
    /// </summary>
    [JsonPropertyName("on_unmatched")]
    public Unmatched? OnUnmatched { get; init; }

    /// <summary>
    /// Rates are per this many units; 1 when left out.
    /// </summary>
    [JsonPropertyName("unit_size")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? UnitSize { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CreateRateCard? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Code, other.Code)
        && global::Meteroid.Equality.Equal(CreditUnit, other.CreditUnit)
        && global::Meteroid.Equality.Equal(Denomination, other.Denomination)
        && global::Meteroid.Equality.Equal(Dimensions, other.Dimensions)
        && global::Meteroid.Equality.Equal(Metric, other.Metric)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(OnUnmatched, other.OnUnmatched)
        && global::Meteroid.Equality.Equal(UnitSize, other.UnitSize)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Code));
        hash.Add(global::Meteroid.Equality.Hash(CreditUnit));
        hash.Add(global::Meteroid.Equality.Hash(Denomination));
        hash.Add(global::Meteroid.Equality.Hash(Dimensions));
        hash.Add(global::Meteroid.Equality.Hash(Metric));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(OnUnmatched));
        hash.Add(global::Meteroid.Equality.Hash(UnitSize));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

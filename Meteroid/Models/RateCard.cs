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
/// Dated rates of a metric's usage by its dimensions: each usage event is rated by the key its
/// dimensions' values match. What it rates is fixed once created.
/// </summary>
public sealed partial record RateCard
{
    /// <summary>
    /// Archived: it prices no new charge; the prices it rates keep rating.
    /// </summary>
    [JsonPropertyName("archived")]
    public required bool Archived { get; init; }

    /// <summary>The <c>code</c> property.</summary>
    [JsonPropertyName("code")]
    public required string Code { get; init; }

    /// <summary>The <c>created_at</c> property.</summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The credit unit the rates are in, on a <c>credit_unit</c> card.
    /// </summary>
    [JsonPropertyName("credit_unit")]
    public CreditUnitRef? CreditUnit { get; init; }

    /// <summary>The <c>denomination</c> property.</summary>
    [JsonPropertyName("denomination")]
    public required Denomination Denomination { get; init; }

    /// <summary>
    /// The event properties a rate's <c>key</c> matches, in its order.
    /// </summary>
    [JsonPropertyName("dimensions")]
    public required IReadOnlyList<string> Dimensions { get; init; }

    /// <summary>The <c>id</c> property.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    /// The metric rated.
    /// </summary>
    [JsonPropertyName("metric")]
    public required MetricRef Metric { get; init; }

    /// <summary>The <c>name</c> property.</summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// What usage no key matches does: <c>hold</c> keeps the invoice waiting until it is rated,
    /// <c>ignore</c> leaves it unbilled.
    /// </summary>
    [JsonPropertyName("on_unmatched")]
    public required Unmatched OnUnmatched { get; init; }

    /// <summary>
    /// Rates are per this many units (1000000: per 1M tokens).
    /// </summary>
    [JsonPropertyName("unit_size")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public required decimal UnitSize { get; init; }

    /// <summary>
    /// The day <c>rates</c> are in force on.
    /// </summary>
    [JsonPropertyName("at")]
    public required DateOnly At { get; init; }

    /// <summary>
    /// The rate of each key and currency in force on <c>at</c>.
    /// </summary>
    [JsonPropertyName("rates")]
    public required IReadOnlyList<Rate> Rates { get; init; }

    /// <summary>
    /// The changes dated after <c>at</c>.
    /// </summary>
    [JsonPropertyName("scheduled")]
    public required IReadOnlyList<Rate> Scheduled { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(RateCard? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Archived, other.Archived)
        && global::Meteroid.Equality.Equal(Code, other.Code)
        && global::Meteroid.Equality.Equal(CreatedAt, other.CreatedAt)
        && global::Meteroid.Equality.Equal(CreditUnit, other.CreditUnit)
        && global::Meteroid.Equality.Equal(Denomination, other.Denomination)
        && global::Meteroid.Equality.Equal(Dimensions, other.Dimensions)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(Metric, other.Metric)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(OnUnmatched, other.OnUnmatched)
        && global::Meteroid.Equality.Equal(UnitSize, other.UnitSize)
        && global::Meteroid.Equality.Equal(At, other.At)
        && global::Meteroid.Equality.Equal(Rates, other.Rates)
        && global::Meteroid.Equality.Equal(Scheduled, other.Scheduled)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Archived));
        hash.Add(global::Meteroid.Equality.Hash(Code));
        hash.Add(global::Meteroid.Equality.Hash(CreatedAt));
        hash.Add(global::Meteroid.Equality.Hash(CreditUnit));
        hash.Add(global::Meteroid.Equality.Hash(Denomination));
        hash.Add(global::Meteroid.Equality.Hash(Dimensions));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(Metric));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(OnUnmatched));
        hash.Add(global::Meteroid.Equality.Hash(UnitSize));
        hash.Add(global::Meteroid.Equality.Hash(At));
        hash.Add(global::Meteroid.Equality.Hash(Rates));
        hash.Add(global::Meteroid.Equality.Hash(Scheduled));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

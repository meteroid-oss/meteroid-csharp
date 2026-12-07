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
/// A dated stretch of the subscription with its own terms.
/// </summary>
public sealed partial record Phase
{
    /// <summary>The <c>add_ons</c> property.</summary>
    [JsonPropertyName("add_ons")]
    public required IReadOnlyList<PhaseAddOn> AddOns { get; init; }

    /// <summary>The <c>charges</c> property.</summary>
    [JsonPropertyName("charges")]
    public required IReadOnlyList<PhaseCharge> Charges { get; init; }

    /// <summary>
    /// The next phase's start; none for the last.
    /// </summary>
    [JsonPropertyName("end_date")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public required DateOnly? EndDate { get; init; }

    /// <summary>The <c>id</c> property.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>The <c>label</c> property.</summary>
    [JsonPropertyName("label")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public required string? Label { get; init; }

    /// <summary>The <c>min_seats</c> property.</summary>
    [JsonPropertyName("min_seats")]
    public required IReadOnlyList<PhaseSeatFloor> MinSeats { get; init; }

    /// <summary>The <c>minimum</c> property.</summary>
    [JsonPropertyName("minimum")]
    public required PhaseMinimum Minimum { get; init; }

    /// <summary>The <c>option</c> property.</summary>
    [JsonPropertyName("option")]
    public string? Option { get; init; }

    /// <summary>The <c>plan_version</c> property.</summary>
    [JsonPropertyName("plan_version")]
    public string? PlanVersion { get; init; }

    /// <summary>The <c>promotions</c> property.</summary>
    [JsonPropertyName("promotions")]
    public required IReadOnlyList<PhasePromotion> Promotions { get; init; }

    /// <summary>The <c>prorated</c> property.</summary>
    [JsonPropertyName("prorated")]
    public required bool Prorated { get; init; }

    /// <summary>The <c>sequence</c> property.</summary>
    [JsonPropertyName("sequence")]
    public required int Sequence { get; init; }

    /// <summary>The <c>start_date</c> property.</summary>
    [JsonPropertyName("start_date")]
    public required DateOnly StartDate { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(Phase? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AddOns, other.AddOns)
        && global::Meteroid.Equality.Equal(Charges, other.Charges)
        && global::Meteroid.Equality.Equal(EndDate, other.EndDate)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(Label, other.Label)
        && global::Meteroid.Equality.Equal(MinSeats, other.MinSeats)
        && global::Meteroid.Equality.Equal(Minimum, other.Minimum)
        && global::Meteroid.Equality.Equal(Option, other.Option)
        && global::Meteroid.Equality.Equal(PlanVersion, other.PlanVersion)
        && global::Meteroid.Equality.Equal(Promotions, other.Promotions)
        && global::Meteroid.Equality.Equal(Prorated, other.Prorated)
        && global::Meteroid.Equality.Equal(Sequence, other.Sequence)
        && global::Meteroid.Equality.Equal(StartDate, other.StartDate)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AddOns));
        hash.Add(global::Meteroid.Equality.Hash(Charges));
        hash.Add(global::Meteroid.Equality.Hash(EndDate));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(Label));
        hash.Add(global::Meteroid.Equality.Hash(MinSeats));
        hash.Add(global::Meteroid.Equality.Hash(Minimum));
        hash.Add(global::Meteroid.Equality.Hash(Option));
        hash.Add(global::Meteroid.Equality.Hash(PlanVersion));
        hash.Add(global::Meteroid.Equality.Hash(Promotions));
        hash.Add(global::Meteroid.Equality.Hash(Prorated));
        hash.Add(global::Meteroid.Equality.Hash(Sequence));
        hash.Add(global::Meteroid.Equality.Hash(StartDate));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

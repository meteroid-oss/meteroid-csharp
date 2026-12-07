// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>The <c>PhaseInput</c> object.</summary>
public sealed partial record PhaseInput
{
    /// <summary>
    /// Every add-on it adds, prices or removes: one it leaves out is held as before any phase.
    /// </summary>
    [JsonPropertyName("add_ons")]
    public IReadOnlyList<PhaseAddOn>? AddOns { get; init; }

    /// <summary>
    /// Every charge the phase prices, adds or removes: one it leaves out bills its price before
    /// any phase.
    /// </summary>
    [JsonPropertyName("charges")]
    public IReadOnlyList<PhaseCharge>? Charges { get; init; }

    /// <summary>The <c>label</c> property.</summary>
    [JsonPropertyName("label")]
    public string? Label { get; init; }

    /// <summary>The <c>min_seats</c> property.</summary>
    [JsonPropertyName("min_seats")]
    public IReadOnlyList<PhaseSeatFloor>? MinSeats { get; init; }

    /// <summary>The <c>minimum</c> property.</summary>
    [JsonPropertyName("minimum")]
    public PhaseMinimum? Minimum { get; init; }

    /// <summary>The <c>plan</c> property.</summary>
    [JsonPropertyName("plan")]
    public PhasePlan? Plan { get; init; }

    /// <summary>
    /// Discounts, credit and features over the phase, given as its own offer.
    /// </summary>
    [JsonPropertyName("promotions")]
    public IReadOnlyList<PhasePromotionInput>? Promotions { get; init; }

    /// <summary>
    /// Starts within a period, the period settled on its day.
    /// </summary>
    [JsonPropertyName("prorated")]
    public bool? Prorated { get; init; }

    /// <summary>
    /// A renewal of the subscription; any day when <c>prorated</c>.
    /// </summary>
    [JsonPropertyName("start_date")]
    public required DateOnly StartDate { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(PhaseInput? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AddOns, other.AddOns)
        && global::Meteroid.Equality.Equal(Charges, other.Charges)
        && global::Meteroid.Equality.Equal(Label, other.Label)
        && global::Meteroid.Equality.Equal(MinSeats, other.MinSeats)
        && global::Meteroid.Equality.Equal(Minimum, other.Minimum)
        && global::Meteroid.Equality.Equal(Plan, other.Plan)
        && global::Meteroid.Equality.Equal(Promotions, other.Promotions)
        && global::Meteroid.Equality.Equal(Prorated, other.Prorated)
        && global::Meteroid.Equality.Equal(StartDate, other.StartDate)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AddOns));
        hash.Add(global::Meteroid.Equality.Hash(Charges));
        hash.Add(global::Meteroid.Equality.Hash(Label));
        hash.Add(global::Meteroid.Equality.Hash(MinSeats));
        hash.Add(global::Meteroid.Equality.Hash(Minimum));
        hash.Add(global::Meteroid.Equality.Hash(Plan));
        hash.Add(global::Meteroid.Equality.Hash(Promotions));
        hash.Add(global::Meteroid.Equality.Hash(Prorated));
        hash.Add(global::Meteroid.Equality.Hash(StartDate));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

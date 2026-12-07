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
/// A phase of a new subscription, starting <c>offset_months</c> after its billing start. What it
/// changes is stated against what the subscription is sold, not against the previous phase;
/// plan charges are named by <c>plan_charge</c>. A live subscription's timeline dates each phase
/// (<c>start_date</c>).
/// </summary>
public sealed partial record CreatePhase
{
    /// <summary>The <c>add_ons</c> property.</summary>
    [JsonPropertyName("add_ons")]
    public IReadOnlyList<PhaseAddOn>? AddOns { get; init; }

    /// <summary>
    /// Every charge the phase prices, adds or removes: one it leaves out bills as sold.
    /// </summary>
    [JsonPropertyName("charges")]
    public IReadOnlyList<PhaseCharge>? Charges { get; init; }

    /// <summary>The <c>label</c> property.</summary>
    [JsonPropertyName("label")]
    public string? Label { get; init; }

    /// <summary>
    /// The least seats billed over the phase. A floor the phase at <c>offset_months: 0</c> sets is
    /// not carried: every later phase, up to one switching plan, states its own (the same one to
    /// keep it), else the phases are refused.
    /// </summary>
    [JsonPropertyName("min_seats")]
    public IReadOnlyList<PhaseSeatFloor>? MinSeats { get; init; }

    /// <summary>The <c>minimum</c> property.</summary>
    [JsonPropertyName("minimum")]
    public PhaseMinimum? Minimum { get; init; }

    /// <summary>
    /// Months from the billing start, a whole number of every period its charges bill on; 0
    /// prices the subscription from its start.
    /// </summary>
    [JsonPropertyName("offset_months")]
    public required int OffsetMonths { get; init; }

    /// <summary>
    /// A later phase only.
    /// </summary>
    [JsonPropertyName("plan")]
    public PhasePlan? Plan { get; init; }

    /// <summary>The <c>promotions</c> property.</summary>
    [JsonPropertyName("promotions")]
    public IReadOnlyList<PhasePromotionInput>? Promotions { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CreatePhase? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AddOns, other.AddOns)
        && global::Meteroid.Equality.Equal(Charges, other.Charges)
        && global::Meteroid.Equality.Equal(Label, other.Label)
        && global::Meteroid.Equality.Equal(MinSeats, other.MinSeats)
        && global::Meteroid.Equality.Equal(Minimum, other.Minimum)
        && global::Meteroid.Equality.Equal(OffsetMonths, other.OffsetMonths)
        && global::Meteroid.Equality.Equal(Plan, other.Plan)
        && global::Meteroid.Equality.Equal(Promotions, other.Promotions)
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
        hash.Add(global::Meteroid.Equality.Hash(OffsetMonths));
        hash.Add(global::Meteroid.Equality.Hash(Plan));
        hash.Add(global::Meteroid.Equality.Hash(Promotions));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

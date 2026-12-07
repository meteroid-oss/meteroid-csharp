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
/// A plan asked for, or a trial of it.
/// </summary>
public sealed partial record RequestedPlan
{
    /// <summary>The <c>id</c> property.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>The <c>plan</c> property.</summary>
    [JsonPropertyName("plan")]
    public required PlanRef Plan { get; init; }

    /// <summary>The <c>trial_days</c> property.</summary>
    [JsonPropertyName("trial_days")]
    public int? TrialDays { get; init; }

    /// <summary>
    /// <c>plan</c>: names this variant of <c>FeatureRequestItem</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = "plan";

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(RequestedPlan? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(Plan, other.Plan)
        && global::Meteroid.Equality.Equal(TrialDays, other.TrialDays)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(Plan));
        hash.Add(global::Meteroid.Equality.Hash(TrialDays));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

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
/// It moves to <c>plan</c>.
/// </summary>
public sealed partial record SwitchWithoutPaymentMethod
{
    /// <summary>
    /// The plan switched to, at its version.
    /// </summary>
    [JsonPropertyName("plan")]
    public required PlanRef Plan { get; init; }

    /// <summary>
    /// <c>switch</c>: names this variant of <c>TrialMissingPaymentMethod</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = "switch";

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(SwitchWithoutPaymentMethod? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Plan, other.Plan)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Plan));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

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
/// Rates set and keys removed together, all from one day (today when left out). Keys not
/// listed keep their rates; a repeated batch changes nothing.
/// </summary>
public sealed partial record SetRates
{
    /// <summary>
    /// The day the whole batch takes effect; today when left out. Only a key's first rate in a
    /// currency may start on a past day.
    /// </summary>
    [JsonPropertyName("effective_from")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<DateOnly?>))]
    public MaybeUnset<DateOnly?> EffectiveFrom { get; init; }

    /// <summary>
    /// Rates to set, 5,000 at most.
    /// </summary>
    [JsonPropertyName("rates")]
    public IReadOnlyList<RateInput>? Rates { get; init; }

    /// <summary>
    /// Keys to remove, 5,000 at most.
    /// </summary>
    [JsonPropertyName("remove")]
    public IReadOnlyList<RateRemoval>? Remove { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(SetRates? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(EffectiveFrom, other.EffectiveFrom)
        && global::Meteroid.Equality.Equal(Rates, other.Rates)
        && global::Meteroid.Equality.Equal(Remove, other.Remove)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(EffectiveFrom));
        hash.Add(global::Meteroid.Equality.Hash(Rates));
        hash.Add(global::Meteroid.Equality.Hash(Remove));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

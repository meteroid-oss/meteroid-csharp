// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>The <c>SlotFee</c> object.</summary>
public sealed partial record SlotFee
{
    /// <summary>The <c>initial_slots</c> property.</summary>
    [JsonPropertyName("initial_slots")]
    public required int InitialSlots { get; init; }

    /// <summary>The <c>max_slots</c> property.</summary>
    [JsonPropertyName("max_slots")]
    public int? MaxSlots { get; init; }

    /// <summary>The <c>min_slots</c> property.</summary>
    [JsonPropertyName("min_slots")]
    public int? MinSlots { get; init; }

    /// <summary>
    /// Tiered, volume or package pricing of the seat count; per seat at <c>unit_rate</c> when absent.
    /// </summary>
    [JsonPropertyName("model")]
    public UsagePricingModel? Model { get; init; }

    /// <summary>The <c>type</c> property.</summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = "SLOT";

    /// <summary>The <c>unit</c> property.</summary>
    [JsonPropertyName("unit")]
    public required string Unit { get; init; }

    /// <summary>
    /// The price of each seat, or of the first tier or package when <c>model</c> prices the count.
    /// </summary>
    [JsonPropertyName("unit_rate")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public required decimal UnitRate { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(SlotFee? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(InitialSlots, other.InitialSlots)
        && global::Meteroid.Equality.Equal(MaxSlots, other.MaxSlots)
        && global::Meteroid.Equality.Equal(MinSlots, other.MinSlots)
        && global::Meteroid.Equality.Equal(Model, other.Model)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(Unit, other.Unit)
        && global::Meteroid.Equality.Equal(UnitRate, other.UnitRate)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(InitialSlots));
        hash.Add(global::Meteroid.Equality.Hash(MaxSlots));
        hash.Add(global::Meteroid.Equality.Hash(MinSlots));
        hash.Add(global::Meteroid.Equality.Hash(Model));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(Unit));
        hash.Add(global::Meteroid.Equality.Hash(UnitRate));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

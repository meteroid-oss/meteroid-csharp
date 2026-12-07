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
/// A managed quantity to create.
/// </summary>
public sealed partial record CreateManagedQuantity
{
    /// <summary>
    /// Lowercase letters, digits, <c>_</c> and <c>-</c>, 64 at most; unique per tenant, immutable.
    /// </summary>
    [JsonPropertyName("code")]
    public required string Code { get; init; }

    /// <summary>
    /// 1 to 255 characters.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// <c>at_period_end</c> when left out.
    /// </summary>
    [JsonPropertyName("on_decrease")]
    public OnDecrease? OnDecrease { get; init; }

    /// <summary>
    /// <c>immediately</c> when left out.
    /// </summary>
    [JsonPropertyName("on_increase")]
    public OnIncrease? OnIncrease { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CreateManagedQuantity? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Code, other.Code)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(OnDecrease, other.OnDecrease)
        && global::Meteroid.Equality.Equal(OnIncrease, other.OnIncrease)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Code));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(OnDecrease));
        hash.Add(global::Meteroid.Equality.Hash(OnIncrease));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

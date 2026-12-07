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
/// How an amendment changes the subscription's charges.
/// </summary>
public sealed partial record ChargeChanges
{
    /// <summary>
    /// Charges beside the plan's, each with one price in the subscription's currency.
    /// </summary>
    [JsonPropertyName("add")]
    public IReadOnlyList<Charge>? Add { get; init; }

    /// <summary>
    /// Charges of the subscription at another price.
    /// </summary>
    [JsonPropertyName("edit")]
    public IReadOnlyList<ChargeOverride>? Edit { get; init; }

    /// <summary>
    /// Charges removed, by product code.
    /// </summary>
    [JsonPropertyName("remove")]
    public IReadOnlyList<string>? Remove { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(ChargeChanges? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Add, other.Add)
        && global::Meteroid.Equality.Equal(Edit, other.Edit)
        && global::Meteroid.Equality.Equal(Remove, other.Remove)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Add));
        hash.Add(global::Meteroid.Equality.Hash(Edit));
        hash.Add(global::Meteroid.Equality.Hash(Remove));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

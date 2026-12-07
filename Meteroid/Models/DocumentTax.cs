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
/// One rate of the document's tax.
/// </summary>
public sealed partial record DocumentTax
{
    /// <summary>
    /// The tax at this rate, in minor units: negative on a credit note.
    /// </summary>
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    /// <summary>
    /// Why the rate is 0; absent on a tax applied.
    /// </summary>
    [JsonPropertyName("exemption")]
    public TaxExemption? Exemption { get; init; }

    /// <summary>
    /// The legal mention of the exemption.
    /// </summary>
    [JsonPropertyName("exemption_reason")]
    public string? ExemptionReason { get; init; }

    /// <summary>
    /// As printed (<c>VAT 20%</c>).
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// A percentage as a decimal string: <c>"20"</c> is 20%.
    /// </summary>
    [JsonPropertyName("rate")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public required decimal Rate { get; init; }

    /// <summary>
    /// The rate's accounting code.
    /// </summary>
    [JsonPropertyName("reference")]
    public string? Reference { get; init; }

    /// <summary>
    /// What the rate applies to, in minor units: negative on a credit note, and where credit or
    /// proration lines net below zero.
    /// </summary>
    [JsonPropertyName("taxable_amount")]
    public required long TaxableAmount { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(DocumentTax? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Amount, other.Amount)
        && global::Meteroid.Equality.Equal(Exemption, other.Exemption)
        && global::Meteroid.Equality.Equal(ExemptionReason, other.ExemptionReason)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(Rate, other.Rate)
        && global::Meteroid.Equality.Equal(Reference, other.Reference)
        && global::Meteroid.Equality.Equal(TaxableAmount, other.TaxableAmount)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Amount));
        hash.Add(global::Meteroid.Equality.Hash(Exemption));
        hash.Add(global::Meteroid.Equality.Hash(ExemptionReason));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(Rate));
        hash.Add(global::Meteroid.Equality.Hash(Reference));
        hash.Add(global::Meteroid.Equality.Hash(TaxableAmount));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

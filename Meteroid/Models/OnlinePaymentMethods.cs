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
/// Card and direct debit through the invoicing entity's providers.
/// </summary>
public sealed partial record OnlinePaymentMethods
{
    /// <summary>
    /// Whether a card pays; as the invoicing entity offers when left out.
    /// </summary>
    [JsonPropertyName("card")]
    public bool? Card { get; init; }

    /// <summary>
    /// Whether a direct debit pays; as the invoicing entity offers when left out.
    /// </summary>
    [JsonPropertyName("direct_debit")]
    public bool? DirectDebit { get; init; }

    /// <summary>
    /// <c>online</c>: names this variant of <c>PaymentMethods</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = "online";

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(OnlinePaymentMethods? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Card, other.Card)
        && global::Meteroid.Equality.Equal(DirectDebit, other.DirectDebit)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Card));
        hash.Add(global::Meteroid.Equality.Hash(DirectDebit));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

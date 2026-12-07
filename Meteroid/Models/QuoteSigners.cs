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
/// Who signs the quote, and how.
/// </summary>
public sealed partial record QuoteSigners
{
    /// <summary>
    /// The seller's signers, after the customer (advanced quoting).
    /// </summary>
    [JsonPropertyName("countersigners")]
    public IReadOnlyList<QuoteCountersigner>? Countersigners { get; init; }

    /// <summary>
    /// <c>simple</c> when left out; <c>verified</c> needs advanced quoting.
    /// </summary>
    [JsonPropertyName("level")]
    public SignatureLevel? Level { get; init; }

    /// <summary>
    /// The customer's signers: more than one needs advanced quoting.
    /// </summary>
    [JsonPropertyName("recipients")]
    public IReadOnlyList<QuoteRecipient>? Recipients { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(QuoteSigners? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Countersigners, other.Countersigners)
        && global::Meteroid.Equality.Equal(Level, other.Level)
        && global::Meteroid.Equality.Equal(Recipients, other.Recipients)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Countersigners));
        hash.Add(global::Meteroid.Equality.Hash(Level));
        hash.Add(global::Meteroid.Equality.Hash(Recipients));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

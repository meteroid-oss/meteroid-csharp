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
/// A quote sent, with the signing link of each signer emailed.
/// </summary>
public sealed partial record SentQuote
{
    /// <summary>The <c>quote</c> property.</summary>
    [JsonPropertyName("quote")]
    public required Quote Quote { get; init; }

    /// <summary>The <c>signing_links</c> property.</summary>
    [JsonPropertyName("signing_links")]
    public required IReadOnlyList<SigningLink> SigningLinks { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(SentQuote? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Quote, other.Quote)
        && global::Meteroid.Equality.Equal(SigningLinks, other.SigningLinks)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Quote));
        hash.Add(global::Meteroid.Equality.Hash(SigningLinks));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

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
/// The next invoice, before and after the offer, tax excluded.
/// </summary>
public sealed partial record NextInvoiceChange
{
    /// <summary>The <c>after</c> property.</summary>
    [JsonPropertyName("after")]
    public required Money After { get; init; }

    /// <summary>The <c>before</c> property.</summary>
    [JsonPropertyName("before")]
    public required Money Before { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(NextInvoiceChange? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(After, other.After)
        && global::Meteroid.Equality.Equal(Before, other.Before)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(After));
        hash.Add(global::Meteroid.Equality.Hash(Before));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

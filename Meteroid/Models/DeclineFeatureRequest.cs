// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>The <c>DeclineFeatureRequest</c> object.</summary>
public sealed partial record DeclineFeatureRequest
{
    /// <summary>
    /// An internal note, never shown to the customer.
    /// </summary>
    [JsonPropertyName("note")]
    public string? Note { get; init; }

    /// <summary>The <c>notify_customer</c> property.</summary>
    [JsonPropertyName("notify_customer")]
    public NotifyCustomer? NotifyCustomer { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(DeclineFeatureRequest? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Note, other.Note)
        && global::Meteroid.Equality.Equal(NotifyCustomer, other.NotifyCustomer)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Note));
        hash.Add(global::Meteroid.Equality.Hash(NotifyCustomer));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

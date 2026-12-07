// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>The <c>AcceptFeatureRequest</c> object.</summary>
public sealed partial record AcceptFeatureRequest
{
    /// <summary>
    /// The overrides to grant. Left out, every feature as asked (a plan, an add-on or a product
    /// asked for is handled outside the request); <c>[]</c> grants none (an upgrade answers it).
    /// </summary>
    [JsonPropertyName("grants")]
    public IReadOnlyList<FeatureRequestGrantInput>? Grants { get; init; }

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
    public bool Equals(AcceptFeatureRequest? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Grants, other.Grants)
        && global::Meteroid.Equality.Equal(Note, other.Note)
        && global::Meteroid.Equality.Equal(NotifyCustomer, other.NotifyCustomer)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Grants));
        hash.Add(global::Meteroid.Equality.Hash(Note));
        hash.Add(global::Meteroid.Equality.Hash(NotifyCustomer));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

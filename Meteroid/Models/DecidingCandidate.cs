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
/// A subscription including the feature at the level, with the value its rows give there.
/// </summary>
public sealed partial record DecidingCandidate
{
    /// <summary>
    /// The resource it is for; absent for a subscription of the customer as a whole.
    /// </summary>
    [JsonPropertyName("resource")]
    public LevelResource? Resource { get; init; }

    /// <summary>The <c>subscription</c> property.</summary>
    [JsonPropertyName("subscription")]
    public required SubscriptionRef Subscription { get; init; }

    /// <summary>The <c>value</c> property.</summary>
    [JsonPropertyName("value")]
    public EntitlementValue? Value { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(DecidingCandidate? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Resource, other.Resource)
        && global::Meteroid.Equality.Equal(Subscription, other.Subscription)
        && global::Meteroid.Equality.Equal(Value, other.Value)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Resource));
        hash.Add(global::Meteroid.Equality.Hash(Subscription));
        hash.Add(global::Meteroid.Equality.Hash(Value));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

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
/// What a subscription's own rows grant on a level another subscription decides: "grants 1k;
/// Pro on the customer decides 10k".
/// </summary>
public sealed partial record SubscriptionGrant
{
    /// <summary>The <c>deciding_plan_name</c> property.</summary>
    [JsonPropertyName("deciding_plan_name")]
    public string? DecidingPlanName { get; init; }

    /// <summary>
    /// The deciding subscription's resource (<c>site=s1</c>); absent for the customer's own.
    /// </summary>
    [JsonPropertyName("deciding_resource_path")]
    public string? DecidingResourcePath { get; init; }

    /// <summary>The <c>deciding_subscription_id</c> property.</summary>
    [JsonPropertyName("deciding_subscription_id")]
    public required string DecidingSubscriptionId { get; init; }

    /// <summary>
    /// Absent when the subscription includes the feature through its product alone.
    /// </summary>
    [JsonPropertyName("value")]
    public EntitlementValue? Value { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(SubscriptionGrant? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(DecidingPlanName, other.DecidingPlanName)
        && global::Meteroid.Equality.Equal(DecidingResourcePath, other.DecidingResourcePath)
        && global::Meteroid.Equality.Equal(DecidingSubscriptionId, other.DecidingSubscriptionId)
        && global::Meteroid.Equality.Equal(Value, other.Value)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(DecidingPlanName));
        hash.Add(global::Meteroid.Equality.Hash(DecidingResourcePath));
        hash.Add(global::Meteroid.Equality.Hash(DecidingSubscriptionId));
        hash.Add(global::Meteroid.Equality.Hash(Value));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

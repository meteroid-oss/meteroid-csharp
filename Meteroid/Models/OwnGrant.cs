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
/// What this subscription's own rows grant on a level another subscription decides.
/// </summary>
public sealed partial record OwnGrant
{
    /// <summary>
    /// The name of the deciding subscription's plan.
    /// </summary>
    [JsonPropertyName("deciding_plan_name")]
    public string? DecidingPlanName { get; init; }

    /// <summary>
    /// The resource the deciding subscription is for; absent for a subscription of the customer
    /// as a whole.
    /// </summary>
    [JsonPropertyName("deciding_resource")]
    public LevelResource? DecidingResource { get; init; }

    /// <summary>The <c>deciding_subscription</c> property.</summary>
    [JsonPropertyName("deciding_subscription")]
    public required SubscriptionRef DecidingSubscription { get; init; }

    /// <summary>
    /// Absent when it includes the feature through its product alone.
    /// </summary>
    [JsonPropertyName("value")]
    public EntitlementValue? Value { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(OwnGrant? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(DecidingPlanName, other.DecidingPlanName)
        && global::Meteroid.Equality.Equal(DecidingResource, other.DecidingResource)
        && global::Meteroid.Equality.Equal(DecidingSubscription, other.DecidingSubscription)
        && global::Meteroid.Equality.Equal(Value, other.Value)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(DecidingPlanName));
        hash.Add(global::Meteroid.Equality.Hash(DecidingResource));
        hash.Add(global::Meteroid.Equality.Hash(DecidingSubscription));
        hash.Add(global::Meteroid.Equality.Hash(Value));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

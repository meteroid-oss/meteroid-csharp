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
/// A feature at one level: the customer as a whole, or the resource the request names.
/// </summary>
public sealed partial record EntitlementLevel
{
    /// <summary>
    /// The subscription whose value applies here, when several include the feature.
    /// </summary>
    [JsonPropertyName("deciding_subscription")]
    public SubscriptionRef? DecidingSubscription { get; init; }

    /// <summary>The <c>level</c> property.</summary>
    [JsonPropertyName("level")]
    public required LevelKind Level { get; init; }

    /// <summary>The <c>origin</c> property.</summary>
    [JsonPropertyName("origin")]
    public Origin? Origin { get; init; }

    /// <summary>
    /// A limit's policy: the feature's, or the one a <c>set</c> row gives in its place.
    /// </summary>
    [JsonPropertyName("policy")]
    public Policy? Policy { get; init; }

    /// <summary>
    /// The level the feature applies per (<c>applies_per</c>, else the customer): its value is the
    /// feature's, and none there means not entitled. The other levels can only cap it.
    /// </summary>
    [JsonPropertyName("primary")]
    public required bool Primary { get; init; }

    /// <summary>
    /// <c>resource_required</c> or <c>not_subscribed</c>.
    /// </summary>
    [JsonPropertyName("reason")]
    public CheckReason? Reason { get; init; }

    /// <summary>
    /// A limit counted from credits that is <c>on</c>: the credit in its unit the deciding
    /// subscription can spend, never below 0.
    /// </summary>
    [JsonPropertyName("remaining")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Remaining { get; init; }

    /// <summary>
    /// With <c>level: resource_type</c>: the resource this level is for.
    /// </summary>
    [JsonPropertyName("resource")]
    public LevelResource? Resource { get; init; }

    /// <summary>
    /// With <c>level: resource_type</c>.
    /// </summary>
    [JsonPropertyName("resource_type")]
    public ResourceTypeRef? ResourceType { get; init; }

    /// <summary>
    /// A limit's usage: the count your app reported, or the metric's events for this level over
    /// <c>window</c>. Absent when it could not be read (warning <c>usage_unavailable</c>).
    /// </summary>
    [JsonPropertyName("used")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Used { get; init; }

    /// <summary>
    /// Absent on the primary level: not entitled (<c>reason</c> tells when a resource is needed).
    /// Absent on another level: nothing caps the value there.
    /// </summary>
    [JsonPropertyName("value")]
    public EntitlementValue? Value { get; init; }

    /// <summary>The <c>window</c> property.</summary>
    [JsonPropertyName("window")]
    public UsageWindow? Window { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(EntitlementLevel? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(DecidingSubscription, other.DecidingSubscription)
        && global::Meteroid.Equality.Equal(Level, other.Level)
        && global::Meteroid.Equality.Equal(Origin, other.Origin)
        && global::Meteroid.Equality.Equal(Policy, other.Policy)
        && global::Meteroid.Equality.Equal(Primary, other.Primary)
        && global::Meteroid.Equality.Equal(Reason, other.Reason)
        && global::Meteroid.Equality.Equal(Remaining, other.Remaining)
        && global::Meteroid.Equality.Equal(Resource, other.Resource)
        && global::Meteroid.Equality.Equal(ResourceType, other.ResourceType)
        && global::Meteroid.Equality.Equal(Used, other.Used)
        && global::Meteroid.Equality.Equal(Value, other.Value)
        && global::Meteroid.Equality.Equal(Window, other.Window)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(DecidingSubscription));
        hash.Add(global::Meteroid.Equality.Hash(Level));
        hash.Add(global::Meteroid.Equality.Hash(Origin));
        hash.Add(global::Meteroid.Equality.Hash(Policy));
        hash.Add(global::Meteroid.Equality.Hash(Primary));
        hash.Add(global::Meteroid.Equality.Hash(Reason));
        hash.Add(global::Meteroid.Equality.Hash(Remaining));
        hash.Add(global::Meteroid.Equality.Hash(Resource));
        hash.Add(global::Meteroid.Equality.Hash(ResourceType));
        hash.Add(global::Meteroid.Equality.Hash(Used));
        hash.Add(global::Meteroid.Equality.Hash(Value));
        hash.Add(global::Meteroid.Equality.Hash(Window));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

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
/// A feature the subscription includes, at the level it includes it.
/// </summary>
public sealed partial record SubscriptionEntitlement
{
    /// <summary>
    /// The resource type the feature applies per; none: the customer.
    /// </summary>
    [JsonPropertyName("applies_per")]
    public ResourceTypeRef? AppliesPer { get; init; }

    /// <summary>The <c>deciding_subscription</c> property.</summary>
    [JsonPropertyName("deciding_subscription")]
    public SubscriptionRef? DecidingSubscription { get; init; }

    /// <summary>The <c>feature</c> property.</summary>
    [JsonPropertyName("feature")]
    public required FeatureRef Feature { get; init; }

    /// <summary>The <c>level</c> property.</summary>
    [JsonPropertyName("level")]
    public required LevelKind Level { get; init; }

    /// <summary>
    /// The feature's name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>The <c>origin</c> property.</summary>
    [JsonPropertyName("origin")]
    public Origin? Origin { get; init; }

    /// <summary>The <c>own_grant</c> property.</summary>
    [JsonPropertyName("own_grant")]
    public OwnGrant? OwnGrant { get; init; }

    /// <summary>The <c>policy</c> property.</summary>
    [JsonPropertyName("policy")]
    public Policy? Policy { get; init; }

    /// <summary>
    /// The product the feature belongs to; none for a feature of the whole catalog.
    /// </summary>
    [JsonPropertyName("product")]
    public ProductRef? Product { get; init; }

    /// <summary>
    /// A limit counted from credits that is <c>on</c>: the credit in its unit the deciding
    /// subscription can spend, never below 0.
    /// </summary>
    [JsonPropertyName("remaining")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Remaining { get; init; }

    /// <summary>
    /// With <c>level: resource_type</c>: the resource the subscription is for.
    /// </summary>
    [JsonPropertyName("resource")]
    public LevelResource? Resource { get; init; }

    /// <summary>
    /// With <c>level: resource_type</c>.
    /// </summary>
    [JsonPropertyName("resource_type")]
    public ResourceTypeRef? ResourceType { get; init; }

    /// <summary>The <c>type</c> property.</summary>
    [JsonPropertyName("type")]
    public required FeatureKind Type { get; init; }

    /// <summary>
    /// What a number or a limit counts.
    /// </summary>
    [JsonPropertyName("unit")]
    public string? Unit { get; init; }

    /// <summary>
    /// A limit's usage at the level: the count your app reported, or the metric's events over
    /// <c>window</c>; absent when it could not be read.
    /// </summary>
    [JsonPropertyName("used")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Used { get; init; }

    /// <summary>
    /// The deciding subscription's value at the level.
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
    public bool Equals(SubscriptionEntitlement? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AppliesPer, other.AppliesPer)
        && global::Meteroid.Equality.Equal(DecidingSubscription, other.DecidingSubscription)
        && global::Meteroid.Equality.Equal(Feature, other.Feature)
        && global::Meteroid.Equality.Equal(Level, other.Level)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(Origin, other.Origin)
        && global::Meteroid.Equality.Equal(OwnGrant, other.OwnGrant)
        && global::Meteroid.Equality.Equal(Policy, other.Policy)
        && global::Meteroid.Equality.Equal(Product, other.Product)
        && global::Meteroid.Equality.Equal(Remaining, other.Remaining)
        && global::Meteroid.Equality.Equal(Resource, other.Resource)
        && global::Meteroid.Equality.Equal(ResourceType, other.ResourceType)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(Unit, other.Unit)
        && global::Meteroid.Equality.Equal(Used, other.Used)
        && global::Meteroid.Equality.Equal(Value, other.Value)
        && global::Meteroid.Equality.Equal(Window, other.Window)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AppliesPer));
        hash.Add(global::Meteroid.Equality.Hash(DecidingSubscription));
        hash.Add(global::Meteroid.Equality.Hash(Feature));
        hash.Add(global::Meteroid.Equality.Hash(Level));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(Origin));
        hash.Add(global::Meteroid.Equality.Hash(OwnGrant));
        hash.Add(global::Meteroid.Equality.Hash(Policy));
        hash.Add(global::Meteroid.Equality.Hash(Product));
        hash.Add(global::Meteroid.Equality.Hash(Remaining));
        hash.Add(global::Meteroid.Equality.Hash(Resource));
        hash.Add(global::Meteroid.Equality.Hash(ResourceType));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(Unit));
        hash.Add(global::Meteroid.Equality.Hash(Used));
        hash.Add(global::Meteroid.Equality.Hash(Value));
        hash.Add(global::Meteroid.Equality.Hash(Window));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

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
/// A level, as checked: the customer as a whole, or the resource the check names.
/// </summary>
public sealed partial record CheckLevel
{
    /// <summary>The <c>allowed</c> property.</summary>
    [JsonPropertyName("allowed")]
    public required bool Allowed { get; init; }

    /// <summary>
    /// The subscription whose value applies here, when several include the feature.
    /// </summary>
    [JsonPropertyName("deciding_subscription")]
    public SubscriptionRef? DecidingSubscription { get; init; }

    /// <summary>The <c>explain</c> property.</summary>
    [JsonPropertyName("explain")]
    public LevelExplain? Explain { get; init; }

    /// <summary>
    /// Past the limit of a level that allows usage past it and bills it.
    /// </summary>
    [JsonPropertyName("in_overage")]
    public required bool InOverage { get; init; }

    /// <summary>The <c>level</c> property.</summary>
    [JsonPropertyName("level")]
    public required LevelKind Level { get; init; }

    /// <summary>The <c>limit</c> property.</summary>
    [JsonPropertyName("limit")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Limit { get; init; }

    /// <summary>The <c>near_limit</c> property.</summary>
    [JsonPropertyName("near_limit")]
    public required bool NearLimit { get; init; }

    /// <summary>
    /// The level the feature applies per (<c>applies_per</c>, else the customer): its value is the
    /// feature's. The other levels can only cap it.
    /// </summary>
    [JsonPropertyName("primary")]
    public required bool Primary { get; init; }

    /// <summary>The <c>reason</c> property.</summary>
    [JsonPropertyName("reason")]
    public CheckReason? Reason { get; init; }

    /// <summary>
    /// A limit counted from credits: the credit in its unit the deciding subscription can spend
    /// (its own and credit of no subscription, restricted to no product or to the feature's),
    /// never below 0.
    /// </summary>
    [JsonPropertyName("remaining")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Remaining { get; init; }

    /// <summary>The <c>reset_at</c> property.</summary>
    [JsonPropertyName("reset_at")]
    public DateTimeOffset? ResetAt { get; init; }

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

    /// <summary>The <c>used</c> property.</summary>
    [JsonPropertyName("used")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Used { get; init; }

    /// <summary>The <c>value</c> property.</summary>
    [JsonPropertyName("value")]
    public EntitlementValue? Value { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CheckLevel? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Allowed, other.Allowed)
        && global::Meteroid.Equality.Equal(DecidingSubscription, other.DecidingSubscription)
        && global::Meteroid.Equality.Equal(Explain, other.Explain)
        && global::Meteroid.Equality.Equal(InOverage, other.InOverage)
        && global::Meteroid.Equality.Equal(Level, other.Level)
        && global::Meteroid.Equality.Equal(Limit, other.Limit)
        && global::Meteroid.Equality.Equal(NearLimit, other.NearLimit)
        && global::Meteroid.Equality.Equal(Primary, other.Primary)
        && global::Meteroid.Equality.Equal(Reason, other.Reason)
        && global::Meteroid.Equality.Equal(Remaining, other.Remaining)
        && global::Meteroid.Equality.Equal(ResetAt, other.ResetAt)
        && global::Meteroid.Equality.Equal(Resource, other.Resource)
        && global::Meteroid.Equality.Equal(ResourceType, other.ResourceType)
        && global::Meteroid.Equality.Equal(Used, other.Used)
        && global::Meteroid.Equality.Equal(Value, other.Value)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Allowed));
        hash.Add(global::Meteroid.Equality.Hash(DecidingSubscription));
        hash.Add(global::Meteroid.Equality.Hash(Explain));
        hash.Add(global::Meteroid.Equality.Hash(InOverage));
        hash.Add(global::Meteroid.Equality.Hash(Level));
        hash.Add(global::Meteroid.Equality.Hash(Limit));
        hash.Add(global::Meteroid.Equality.Hash(NearLimit));
        hash.Add(global::Meteroid.Equality.Hash(Primary));
        hash.Add(global::Meteroid.Equality.Hash(Reason));
        hash.Add(global::Meteroid.Equality.Hash(Remaining));
        hash.Add(global::Meteroid.Equality.Hash(ResetAt));
        hash.Add(global::Meteroid.Equality.Hash(Resource));
        hash.Add(global::Meteroid.Equality.Hash(ResourceType));
        hash.Add(global::Meteroid.Equality.Hash(Used));
        hash.Add(global::Meteroid.Equality.Hash(Value));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

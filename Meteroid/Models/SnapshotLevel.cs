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
/// A feature at one level, as the snapshot reads it.
/// </summary>
public sealed partial record SnapshotLevel
{
    /// <summary>The <c>deciding_subscription_id</c> property.</summary>
    [JsonPropertyName("deciding_subscription_id")]
    public string? DecidingSubscriptionId { get; init; }

    /// <summary>
    /// The level's resource type code, e.g. <c>site</c>; absent for the customer level.
    /// </summary>
    [JsonPropertyName("level")]
    public string? Level { get; init; }

    /// <summary>
    /// The row that set the value, with its source's name; absent without a value.
    /// </summary>
    [JsonPropertyName("origin")]
    public EntitlementContribution? Origin { get; init; }

    /// <summary>
    /// <c>""</c> for the customer, else <c>&lt;type code&gt;=&lt;key value&gt;</c>.
    /// </summary>
    [JsonPropertyName("path")]
    public required string Path { get; init; }

    /// <summary>The <c>policy</c> property.</summary>
    [JsonPropertyName("policy")]
    public required FeaturePolicy Policy { get; init; }

    /// <summary>
    /// <c>RESOURCE_REQUIRED</c> or <c>NOT_SUBSCRIBED</c> when the level needs another resource.
    /// </summary>
    [JsonPropertyName("reason")]
    public EntitlementCheckReason? Reason { get; init; }

    /// <summary>
    /// A limit counted from a credit balance: the balance, never below 0.
    /// </summary>
    [JsonPropertyName("remaining")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Remaining { get; init; }

    /// <summary>The <c>reset_at</c> property.</summary>
    [JsonPropertyName("reset_at")]
    public DateTimeOffset? ResetAt { get; init; }

    /// <summary>The <c>used</c> property.</summary>
    [JsonPropertyName("used")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Used { get; init; }

    /// <summary>
    /// Absent without a value: see <c>reason</c>; else nothing is imposed, or on the feature's own
    /// level, it is not entitled.
    /// </summary>
    [JsonPropertyName("value")]
    public EntitlementValue? Value { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(SnapshotLevel? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(DecidingSubscriptionId, other.DecidingSubscriptionId)
        && global::Meteroid.Equality.Equal(Level, other.Level)
        && global::Meteroid.Equality.Equal(Origin, other.Origin)
        && global::Meteroid.Equality.Equal(Path, other.Path)
        && global::Meteroid.Equality.Equal(Policy, other.Policy)
        && global::Meteroid.Equality.Equal(Reason, other.Reason)
        && global::Meteroid.Equality.Equal(Remaining, other.Remaining)
        && global::Meteroid.Equality.Equal(ResetAt, other.ResetAt)
        && global::Meteroid.Equality.Equal(Used, other.Used)
        && global::Meteroid.Equality.Equal(Value, other.Value)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(DecidingSubscriptionId));
        hash.Add(global::Meteroid.Equality.Hash(Level));
        hash.Add(global::Meteroid.Equality.Hash(Origin));
        hash.Add(global::Meteroid.Equality.Hash(Path));
        hash.Add(global::Meteroid.Equality.Hash(Policy));
        hash.Add(global::Meteroid.Equality.Hash(Reason));
        hash.Add(global::Meteroid.Equality.Hash(Remaining));
        hash.Add(global::Meteroid.Equality.Hash(ResetAt));
        hash.Add(global::Meteroid.Equality.Hash(Used));
        hash.Add(global::Meteroid.Equality.Hash(Value));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

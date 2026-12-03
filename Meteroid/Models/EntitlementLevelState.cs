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
/// A feature at one level of the path: the customer, or the resource the request names.
/// </summary>
public sealed partial record EntitlementLevelState
{
    /// <summary>The <c>allowed</c> property.</summary>
    [JsonPropertyName("allowed")]
    public required bool Allowed { get; init; }

    /// <summary>The <c>deciding_subscription_id</c> property.</summary>
    [JsonPropertyName("deciding_subscription_id")]
    public string? DecidingSubscriptionId { get; init; }

    /// <summary>The <c>explain</c> property.</summary>
    [JsonPropertyName("explain")]
    public LevelExplain? Explain { get; init; }

    /// <summary>
    /// Past the limit of a level that allows and bills.
    /// </summary>
    [JsonPropertyName("in_overage")]
    public required bool InOverage { get; init; }

    /// <summary>
    /// The level's resource type code, e.g. <c>site</c>; absent for the customer level.
    /// </summary>
    [JsonPropertyName("level")]
    public string? Level { get; init; }

    /// <summary>The <c>limit</c> property.</summary>
    [JsonPropertyName("limit")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Limit { get; init; }

    /// <summary>The <c>near_limit</c> property.</summary>
    [JsonPropertyName("near_limit")]
    public required bool NearLimit { get; init; }

    /// <summary>
    /// <c>""</c> for the customer, else <c>&lt;type code&gt;=&lt;key value&gt;</c>.
    /// </summary>
    [JsonPropertyName("path")]
    public required string Path { get; init; }

    /// <summary>The <c>reason</c> property.</summary>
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

    /// <summary>The <c>value</c> property.</summary>
    [JsonPropertyName("value")]
    public EntitlementValue? Value { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(EntitlementLevelState? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Allowed, other.Allowed)
        && global::Meteroid.Equality.Equal(DecidingSubscriptionId, other.DecidingSubscriptionId)
        && global::Meteroid.Equality.Equal(Explain, other.Explain)
        && global::Meteroid.Equality.Equal(InOverage, other.InOverage)
        && global::Meteroid.Equality.Equal(Level, other.Level)
        && global::Meteroid.Equality.Equal(Limit, other.Limit)
        && global::Meteroid.Equality.Equal(NearLimit, other.NearLimit)
        && global::Meteroid.Equality.Equal(Path, other.Path)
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
        hash.Add(global::Meteroid.Equality.Hash(Allowed));
        hash.Add(global::Meteroid.Equality.Hash(DecidingSubscriptionId));
        hash.Add(global::Meteroid.Equality.Hash(Explain));
        hash.Add(global::Meteroid.Equality.Hash(InOverage));
        hash.Add(global::Meteroid.Equality.Hash(Level));
        hash.Add(global::Meteroid.Equality.Hash(Limit));
        hash.Add(global::Meteroid.Equality.Hash(NearLimit));
        hash.Add(global::Meteroid.Equality.Hash(Path));
        hash.Add(global::Meteroid.Equality.Hash(Reason));
        hash.Add(global::Meteroid.Equality.Hash(Remaining));
        hash.Add(global::Meteroid.Equality.Hash(ResetAt));
        hash.Add(global::Meteroid.Equality.Hash(Used));
        hash.Add(global::Meteroid.Equality.Hash(Value));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

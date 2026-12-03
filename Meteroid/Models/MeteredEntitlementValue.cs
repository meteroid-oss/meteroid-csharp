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
/// A limit: no <c>limit</c> is unlimited, <c>enabled: false</c> is off. Resets, behavior at the limit and
/// thresholds are the feature's <c>policy</c> or a Set to row's <c>policy_override</c>. The deprecated terms
/// are read on writes: a Set to row takes them as its override, others refuse them unless equal.
/// </summary>
public sealed partial record MeteredEntitlementValue
{
    /// <summary>The <c>enabled</c> property.</summary>
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; }

    /// <summary>
    /// Deprecated: the policy's <c>grace_pct</c>.
    /// </summary>
    [JsonPropertyName("grace_pct")]
    [Obsolete("Deprecated by the API.")]
    public int? GracePct { get; init; }

    /// <summary>
    /// Deprecated: no longer supported, a limit applies per resource instead (<c>level</c>). Only
    /// <c>null</c> is accepted.
    /// </summary>
    [JsonPropertyName("group_by")]
    [Obsolete("Deprecated by the API.")]
    public string? GroupBy { get; init; }

    /// <summary>The <c>limit</c> property.</summary>
    [JsonPropertyName("limit")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Limit { get; init; }

    /// <summary>
    /// Deprecated: the policy's <c>at_limit</c> (<c>ALLOW</c> is <c>ALLOW_AND_BILL</c>, <c>BLOCK</c> is <c>DENY</c>).
    /// </summary>
    [JsonPropertyName("overage_behavior")]
    public EntitlementOverageBehavior? OverageBehavior { get; init; }

    /// <summary>
    /// Deprecated: the policy's <c>resets</c> and <c>period</c>. Write-only, like the terms below: one
    /// omitted keeps the policy in effect; <c>null</c> sets the others to their default.
    /// </summary>
    [JsonPropertyName("reset_period")]
    public ResetPeriod? ResetPeriod { get; init; }

    /// <summary>
    /// Deprecated: the policy's <c>thresholds</c>.
    /// </summary>
    [JsonPropertyName("thresholds")]
    [Obsolete("Deprecated by the API.")]
    public IReadOnlyList<int>? Thresholds { get; init; }

    /// <summary>The <c>type</c> property.</summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = "METERED";

    /// <summary>
    /// Deprecated: a single threshold, read only when <c>thresholds</c> is omitted or empty.
    /// </summary>
    [JsonPropertyName("warning_threshold_pct")]
    [Obsolete("Deprecated by the API.")]
    public int? WarningThresholdPct { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(MeteredEntitlementValue? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Enabled, other.Enabled)
        && global::Meteroid.Equality.Equal(GracePct, other.GracePct)
        && global::Meteroid.Equality.Equal(GroupBy, other.GroupBy)
        && global::Meteroid.Equality.Equal(Limit, other.Limit)
        && global::Meteroid.Equality.Equal(OverageBehavior, other.OverageBehavior)
        && global::Meteroid.Equality.Equal(ResetPeriod, other.ResetPeriod)
        && global::Meteroid.Equality.Equal(Thresholds, other.Thresholds)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(WarningThresholdPct, other.WarningThresholdPct)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Enabled));
        hash.Add(global::Meteroid.Equality.Hash(GracePct));
        hash.Add(global::Meteroid.Equality.Hash(GroupBy));
        hash.Add(global::Meteroid.Equality.Hash(Limit));
        hash.Add(global::Meteroid.Equality.Hash(OverageBehavior));
        hash.Add(global::Meteroid.Equality.Hash(ResetPeriod));
        hash.Add(global::Meteroid.Equality.Hash(Thresholds));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(WarningThresholdPct));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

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
/// Whether the customer may use <c>requested</c> more of a feature now: every level must allow.
/// </summary>
public sealed partial record EntitlementCheck
{
    /// <summary>The <c>allowed</c> property.</summary>
    [JsonPropertyName("allowed")]
    public required bool Allowed { get; init; }

    /// <summary>
    /// When the usage the answer uses was counted: now, or, while usage cannot be read, the
    /// last live count (<c>usage_source: live</c>).
    /// </summary>
    [JsonPropertyName("as_of")]
    public required DateTimeOffset AsOf { get; init; }

    /// <summary>
    /// Attributes the request asserted that the stored resource holds other values of: the
    /// stored ones were used.
    /// </summary>
    [JsonPropertyName("attributes_ignored")]
    public required IReadOnlyList<string> AttributesIgnored { get; init; }

    /// <summary>The <c>feature</c> property.</summary>
    [JsonPropertyName("feature")]
    public required FeatureRef Feature { get; init; }

    /// <summary>The <c>hint</c> property.</summary>
    [JsonPropertyName("hint")]
    public CheckHint? Hint { get; init; }

    /// <summary>
    /// The request goes past a limit that allows usage past it and bills it: allowed, and billed.
    /// </summary>
    [JsonPropertyName("in_overage")]
    public required bool InOverage { get; init; }

    /// <summary>
    /// The primary level first.
    /// </summary>
    [JsonPropertyName("levels")]
    public required IReadOnlyList<CheckLevel> Levels { get; init; }

    /// <summary>The <c>limit</c> property.</summary>
    [JsonPropertyName("limit")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Limit { get; init; }

    /// <summary>
    /// A level is within 5% of a limit that refuses, or past it: check before every use, and do
    /// not cache an answer that allows.
    /// </summary>
    [JsonPropertyName("near_limit")]
    public required bool NearLimit { get; init; }

    /// <summary>
    /// Absent when allowed.
    /// </summary>
    [JsonPropertyName("reason")]
    public CheckReason? Reason { get; init; }

    /// <summary>The <c>reason_type</c> property.</summary>
    [JsonPropertyName("reason_type")]
    public CheckReasonType? ReasonType { get; init; }

    /// <summary>
    /// Left before the limit, not counting its grace; on a limit counted from credits, the
    /// balance <c>requested</c> (in credits) is weighed against.
    /// </summary>
    [JsonPropertyName("remaining")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Remaining { get; init; }

    /// <summary>
    /// When a refusal may lift: the latest reset among the refusing levels when each is a limit
    /// that resets, or 30 seconds ahead when usage could not be read.
    /// </summary>
    [JsonPropertyName("retry_at")]
    public DateTimeOffset? RetryAt { get; init; }

    /// <summary>
    /// The customer's spend limits whose usage charges reached their amount. They never make
    /// the check refuse: stopping usage at a limit whose <c>action</c> is <c>stop</c> is up to you.
    /// </summary>
    [JsonPropertyName("spend_limits_reached")]
    public IReadOnlyList<SpendLimitReached>? SpendLimitsReached { get; init; }

    /// <summary>The <c>usage_source</c> property.</summary>
    [JsonPropertyName("usage_source")]
    public required UsageSource UsageSource { get; init; }

    /// <summary>
    /// <c>used</c>, <c>limit</c> and <c>remaining</c> are the refusing level's, else the primary level's; absent
    /// without a limit.
    /// </summary>
    [JsonPropertyName("used")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Used { get; init; }

    /// <summary>
    /// The primary level's value, capped by the other levels.
    /// </summary>
    [JsonPropertyName("value")]
    public EntitlementValue? Value { get; init; }

    /// <summary>
    /// <c>usage_unavailable</c>: a level's usage could not be read, its <c>used</c> is absent.
    /// </summary>
    [JsonPropertyName("warnings")]
    public required IReadOnlyList<string> Warnings { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(EntitlementCheck? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Allowed, other.Allowed)
        && global::Meteroid.Equality.Equal(AsOf, other.AsOf)
        && global::Meteroid.Equality.Equal(AttributesIgnored, other.AttributesIgnored)
        && global::Meteroid.Equality.Equal(Feature, other.Feature)
        && global::Meteroid.Equality.Equal(Hint, other.Hint)
        && global::Meteroid.Equality.Equal(InOverage, other.InOverage)
        && global::Meteroid.Equality.Equal(Levels, other.Levels)
        && global::Meteroid.Equality.Equal(Limit, other.Limit)
        && global::Meteroid.Equality.Equal(NearLimit, other.NearLimit)
        && global::Meteroid.Equality.Equal(Reason, other.Reason)
        && global::Meteroid.Equality.Equal(ReasonType, other.ReasonType)
        && global::Meteroid.Equality.Equal(Remaining, other.Remaining)
        && global::Meteroid.Equality.Equal(RetryAt, other.RetryAt)
        && global::Meteroid.Equality.Equal(SpendLimitsReached, other.SpendLimitsReached)
        && global::Meteroid.Equality.Equal(UsageSource, other.UsageSource)
        && global::Meteroid.Equality.Equal(Used, other.Used)
        && global::Meteroid.Equality.Equal(Value, other.Value)
        && global::Meteroid.Equality.Equal(Warnings, other.Warnings)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Allowed));
        hash.Add(global::Meteroid.Equality.Hash(AsOf));
        hash.Add(global::Meteroid.Equality.Hash(AttributesIgnored));
        hash.Add(global::Meteroid.Equality.Hash(Feature));
        hash.Add(global::Meteroid.Equality.Hash(Hint));
        hash.Add(global::Meteroid.Equality.Hash(InOverage));
        hash.Add(global::Meteroid.Equality.Hash(Levels));
        hash.Add(global::Meteroid.Equality.Hash(Limit));
        hash.Add(global::Meteroid.Equality.Hash(NearLimit));
        hash.Add(global::Meteroid.Equality.Hash(Reason));
        hash.Add(global::Meteroid.Equality.Hash(ReasonType));
        hash.Add(global::Meteroid.Equality.Hash(Remaining));
        hash.Add(global::Meteroid.Equality.Hash(RetryAt));
        hash.Add(global::Meteroid.Equality.Hash(SpendLimitsReached));
        hash.Add(global::Meteroid.Equality.Hash(UsageSource));
        hash.Add(global::Meteroid.Equality.Hash(Used));
        hash.Add(global::Meteroid.Equality.Hash(Value));
        hash.Add(global::Meteroid.Equality.Hash(Warnings));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

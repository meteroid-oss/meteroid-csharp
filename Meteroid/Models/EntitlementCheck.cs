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
/// Whether a customer may consume more of a feature now. Every level on the path must allow.
/// </summary>
public sealed partial record EntitlementCheck
{
    /// <summary>The <c>allowed</c> property.</summary>
    [JsonPropertyName("allowed")]
    public required bool Allowed { get; init; }

    /// <summary>
    /// When the answer was given; while usage cannot be read, when the usage that answered was last
    /// counted.
    /// </summary>
    [JsonPropertyName("as_of")]
    public required DateTimeOffset AsOf { get; init; }

    /// <summary>The <c>attributes_ignored</c> property.</summary>
    [JsonPropertyName("attributes_ignored")]
    public required IReadOnlyList<string> AttributesIgnored { get; init; }

    /// <summary>
    /// True when the usage was read when checking.
    /// </summary>
    [JsonPropertyName("exact")]
    public required bool Exact { get; init; }

    /// <summary>The <c>feature</c> property.</summary>
    [JsonPropertyName("feature")]
    public required EntitlementCheckFeature Feature { get; init; }

    /// <summary>
    /// Same as <c>allowed</c>.
    /// </summary>
    [JsonPropertyName("has_access")]
    public required bool HasAccess { get; init; }

    /// <summary>
    /// <c>resource_omitted</c>: customer subscriptions answered while resource ones include the feature.
    /// </summary>
    [JsonPropertyName("hint")]
    public string? Hint { get; init; }

    /// <summary>
    /// A limit that allows overage is exceeded by the request: access is granted, and billed.
    /// </summary>
    [JsonPropertyName("in_overage")]
    public required bool InOverage { get; init; }

    /// <summary>
    /// Deprecated: always 0.
    /// </summary>
    [JsonPropertyName("lag_ms")]
    public required long LagMs { get; init; }

    /// <summary>The <c>levels</c> property.</summary>
    [JsonPropertyName("levels")]
    public required IReadOnlyList<EntitlementLevelState> Levels { get; init; }

    /// <summary>The <c>limit</c> property.</summary>
    [JsonPropertyName("limit")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Limit { get; init; }

    /// <summary>
    /// Deprecated: always empty. Customer-specific limits are entitlement overrides, reported in
    /// <c>used</c>, <c>limit</c> and <c>remaining</c>.
    /// </summary>
    [JsonPropertyName("limits")]
    public required IReadOnlyList<EntitlementCheckLimit> Limits { get; init; }

    /// <summary>
    /// True when a level is within 5% of its hard limit or past it (used against the limit). While
    /// true, check before every request and do not cache an answer that grants access.
    /// </summary>
    [JsonPropertyName("near_limit")]
    public required bool NearLimit { get; init; }

    /// <summary>
    /// The current period of the limit's usage; absent for a limit counted by your app.
    /// </summary>
    [JsonPropertyName("period")]
    public EntitlementCheckPeriod? Period { get; init; }

    /// <summary>The <c>reason</c> property.</summary>
    [JsonPropertyName("reason")]
    public required EntitlementCheckReason Reason { get; init; }

    /// <summary>The <c>reason_type</c> property.</summary>
    [JsonPropertyName("reason_type")]
    public EntitlementCheckReasonType? ReasonType { get; init; }

    /// <summary>
    /// Units left before the limit, grace excluded; for a limit counted from a credit balance, the
    /// balance (<c>requested</c> is in credits).
    /// </summary>
    [JsonPropertyName("remaining")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Remaining { get; init; }

    /// <summary>
    /// When to check again, in milliseconds.
    /// </summary>
    [JsonPropertyName("retry_after_ms")]
    public long? RetryAfterMs { get; init; }

    /// <summary>The <c>usage_source</c> property.</summary>
    [JsonPropertyName("usage_source")]
    public required UsageSource UsageSource { get; init; }

    /// <summary>
    /// <c>used</c>, <c>limit</c>, <c>remaining</c> and <c>period</c> report the level that denies, else the feature's
    /// own. Absent without a limit.
    /// </summary>
    [JsonPropertyName("used")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Used { get; init; }

    /// <summary>
    /// The value of a <c>VALUE</c> feature.
    /// </summary>
    [JsonPropertyName("value")]
    public ConfigValue? Value { get; init; }

    /// <summary>The <c>warnings</c> property.</summary>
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
        && global::Meteroid.Equality.Equal(Exact, other.Exact)
        && global::Meteroid.Equality.Equal(Feature, other.Feature)
        && global::Meteroid.Equality.Equal(HasAccess, other.HasAccess)
        && global::Meteroid.Equality.Equal(Hint, other.Hint)
        && global::Meteroid.Equality.Equal(InOverage, other.InOverage)
        && global::Meteroid.Equality.Equal(LagMs, other.LagMs)
        && global::Meteroid.Equality.Equal(Levels, other.Levels)
        && global::Meteroid.Equality.Equal(Limit, other.Limit)
        && global::Meteroid.Equality.Equal(Limits, other.Limits)
        && global::Meteroid.Equality.Equal(NearLimit, other.NearLimit)
        && global::Meteroid.Equality.Equal(Period, other.Period)
        && global::Meteroid.Equality.Equal(Reason, other.Reason)
        && global::Meteroid.Equality.Equal(ReasonType, other.ReasonType)
        && global::Meteroid.Equality.Equal(Remaining, other.Remaining)
        && global::Meteroid.Equality.Equal(RetryAfterMs, other.RetryAfterMs)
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
        hash.Add(global::Meteroid.Equality.Hash(Exact));
        hash.Add(global::Meteroid.Equality.Hash(Feature));
        hash.Add(global::Meteroid.Equality.Hash(HasAccess));
        hash.Add(global::Meteroid.Equality.Hash(Hint));
        hash.Add(global::Meteroid.Equality.Hash(InOverage));
        hash.Add(global::Meteroid.Equality.Hash(LagMs));
        hash.Add(global::Meteroid.Equality.Hash(Levels));
        hash.Add(global::Meteroid.Equality.Hash(Limit));
        hash.Add(global::Meteroid.Equality.Hash(Limits));
        hash.Add(global::Meteroid.Equality.Hash(NearLimit));
        hash.Add(global::Meteroid.Equality.Hash(Period));
        hash.Add(global::Meteroid.Equality.Hash(Reason));
        hash.Add(global::Meteroid.Equality.Hash(ReasonType));
        hash.Add(global::Meteroid.Equality.Hash(Remaining));
        hash.Add(global::Meteroid.Equality.Hash(RetryAfterMs));
        hash.Add(global::Meteroid.Equality.Hash(UsageSource));
        hash.Add(global::Meteroid.Equality.Hash(Used));
        hash.Add(global::Meteroid.Equality.Hash(Value));
        hash.Add(global::Meteroid.Equality.Hash(Warnings));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

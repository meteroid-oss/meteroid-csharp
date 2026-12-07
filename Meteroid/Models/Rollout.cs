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
/// A price change carried to the live subscriptions of a plan's versions.
/// </summary>
public sealed partial record Rollout
{
    /// <summary>The <c>counts</c> property.</summary>
    [JsonPropertyName("counts")]
    public required RolloutCounts Counts { get; init; }

    /// <summary>The <c>created_at</c> property.</summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The currencies it is limited to; empty: every currency.
    /// </summary>
    [JsonPropertyName("currencies")]
    public required IReadOnlyList<string> Currencies { get; init; }

    /// <summary>The <c>finished_at</c> property.</summary>
    [JsonPropertyName("finished_at")]
    public DateTimeOffset? FinishedAt { get; init; }

    /// <summary>
    /// The first and last dates a subscription moves on.
    /// </summary>
    [JsonPropertyName("first_date")]
    public DateOnly? FirstDate { get; init; }

    /// <summary>The <c>id</c> property.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>The <c>index_percent</c> property.</summary>
    [JsonPropertyName("index_percent")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? IndexPercent { get; init; }

    /// <summary>The <c>kind</c> property.</summary>
    [JsonPropertyName("kind")]
    public required RolloutKind Kind { get; init; }

    /// <summary>The <c>last_date</c> property.</summary>
    [JsonPropertyName("last_date")]
    public DateOnly? LastDate { get; init; }

    /// <summary>The <c>name</c> property.</summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// A plan move archiving its source plan when scheduled.
    /// </summary>
    [JsonPropertyName("retire_source")]
    public required bool RetireSource { get; init; }

    /// <summary>
    /// Bumped by each edit of its settings, its subscriptions prepared again.
    /// </summary>
    [JsonPropertyName("revision")]
    public required int Revision { get; init; }

    /// <summary>The <c>scheduled_at</c> property.</summary>
    [JsonPropertyName("scheduled_at")]
    public DateTimeOffset? ScheduledAt { get; init; }

    /// <summary>The <c>settings</c> property.</summary>
    [JsonPropertyName("settings")]
    public required RolloutSettings Settings { get; init; }

    /// <summary>
    /// The plan whose subscriptions move.
    /// </summary>
    [JsonPropertyName("source_plan")]
    public required PlanRef SourcePlan { get; init; }

    /// <summary>
    /// The versions whose subscriptions move; empty: every version but the target.
    /// </summary>
    [JsonPropertyName("source_versions")]
    public required IReadOnlyList<int> SourceVersions { get; init; }

    /// <summary>The <c>status</c> property.</summary>
    [JsonPropertyName("status")]
    public required RolloutStatus Status { get; init; }

    /// <summary>
    /// What a move moves to, at its version.
    /// </summary>
    [JsonPropertyName("target_plan")]
    public PlanRef? TargetPlan { get; init; }

    /// <summary>The <c>totals</c> property.</summary>
    [JsonPropertyName("totals")]
    public required IReadOnlyList<RolloutTotal> Totals { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(Rollout? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Counts, other.Counts)
        && global::Meteroid.Equality.Equal(CreatedAt, other.CreatedAt)
        && global::Meteroid.Equality.Equal(Currencies, other.Currencies)
        && global::Meteroid.Equality.Equal(FinishedAt, other.FinishedAt)
        && global::Meteroid.Equality.Equal(FirstDate, other.FirstDate)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(IndexPercent, other.IndexPercent)
        && global::Meteroid.Equality.Equal(Kind, other.Kind)
        && global::Meteroid.Equality.Equal(LastDate, other.LastDate)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(RetireSource, other.RetireSource)
        && global::Meteroid.Equality.Equal(Revision, other.Revision)
        && global::Meteroid.Equality.Equal(ScheduledAt, other.ScheduledAt)
        && global::Meteroid.Equality.Equal(Settings, other.Settings)
        && global::Meteroid.Equality.Equal(SourcePlan, other.SourcePlan)
        && global::Meteroid.Equality.Equal(SourceVersions, other.SourceVersions)
        && global::Meteroid.Equality.Equal(Status, other.Status)
        && global::Meteroid.Equality.Equal(TargetPlan, other.TargetPlan)
        && global::Meteroid.Equality.Equal(Totals, other.Totals)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Counts));
        hash.Add(global::Meteroid.Equality.Hash(CreatedAt));
        hash.Add(global::Meteroid.Equality.Hash(Currencies));
        hash.Add(global::Meteroid.Equality.Hash(FinishedAt));
        hash.Add(global::Meteroid.Equality.Hash(FirstDate));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(IndexPercent));
        hash.Add(global::Meteroid.Equality.Hash(Kind));
        hash.Add(global::Meteroid.Equality.Hash(LastDate));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(RetireSource));
        hash.Add(global::Meteroid.Equality.Hash(Revision));
        hash.Add(global::Meteroid.Equality.Hash(ScheduledAt));
        hash.Add(global::Meteroid.Equality.Hash(Settings));
        hash.Add(global::Meteroid.Equality.Hash(SourcePlan));
        hash.Add(global::Meteroid.Equality.Hash(SourceVersions));
        hash.Add(global::Meteroid.Equality.Hash(Status));
        hash.Add(global::Meteroid.Equality.Hash(TargetPlan));
        hash.Add(global::Meteroid.Equality.Hash(Totals));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

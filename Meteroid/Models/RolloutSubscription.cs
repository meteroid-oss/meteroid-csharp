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
/// One subscription of a rollout: where it stands and what it is, or was, written.
/// </summary>
public sealed partial record RolloutSubscription
{
    /// <summary>The <c>applied_at</c> property.</summary>
    [JsonPropertyName("applied_at")]
    public DateTimeOffset? AppliedAt { get; init; }

    /// <summary>The <c>customer</c> property.</summary>
    [JsonPropertyName("customer")]
    public required CustomerRef Customer { get; init; }

    /// <summary>
    /// Why it is left out, blocked, changed or withdrawn.
    /// </summary>
    [JsonPropertyName("detail")]
    public string? Detail { get; init; }

    /// <summary>
    /// The day its customer is told.
    /// </summary>
    [JsonPropertyName("notice_on")]
    public DateOnly? NoticeOn { get; init; }

    /// <summary>The <c>notice_sent_at</c> property.</summary>
    [JsonPropertyName("notice_sent_at")]
    public DateTimeOffset? NoticeSentAt { get; init; }

    /// <summary>
    /// Whether its customer is sent the notice.
    /// </summary>
    [JsonPropertyName("notify")]
    public required bool Notify { get; init; }

    /// <summary>
    /// What it is proposed, or was written; absent when left out or blocked.
    /// </summary>
    [JsonPropertyName("price_change")]
    public PriceChange? PriceChange { get; init; }

    /// <summary>The <c>review</c> property.</summary>
    [JsonPropertyName("review")]
    public required RolloutReview Review { get; init; }

    /// <summary>The <c>segment</c> property.</summary>
    [JsonPropertyName("segment")]
    public RolloutSegment? Segment { get; init; }

    /// <summary>The <c>segment_reasons</c> property.</summary>
    [JsonPropertyName("segment_reasons")]
    public required IReadOnlyList<RolloutSegmentReason> SegmentReasons { get; init; }

    /// <summary>The <c>status</c> property.</summary>
    [JsonPropertyName("status")]
    public required RolloutSubscriptionStatus Status { get; init; }

    /// <summary>The <c>subscription</c> property.</summary>
    [JsonPropertyName("subscription")]
    public required SubscriptionRef Subscription { get; init; }

    /// <summary>The <c>track</c> property.</summary>
    [JsonPropertyName("track")]
    public RolloutTrack? Track { get; init; }

    /// <summary>The <c>written_at</c> property.</summary>
    [JsonPropertyName("written_at")]
    public DateTimeOffset? WrittenAt { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(RolloutSubscription? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AppliedAt, other.AppliedAt)
        && global::Meteroid.Equality.Equal(Customer, other.Customer)
        && global::Meteroid.Equality.Equal(Detail, other.Detail)
        && global::Meteroid.Equality.Equal(NoticeOn, other.NoticeOn)
        && global::Meteroid.Equality.Equal(NoticeSentAt, other.NoticeSentAt)
        && global::Meteroid.Equality.Equal(Notify, other.Notify)
        && global::Meteroid.Equality.Equal(PriceChange, other.PriceChange)
        && global::Meteroid.Equality.Equal(Review, other.Review)
        && global::Meteroid.Equality.Equal(Segment, other.Segment)
        && global::Meteroid.Equality.Equal(SegmentReasons, other.SegmentReasons)
        && global::Meteroid.Equality.Equal(Status, other.Status)
        && global::Meteroid.Equality.Equal(Subscription, other.Subscription)
        && global::Meteroid.Equality.Equal(Track, other.Track)
        && global::Meteroid.Equality.Equal(WrittenAt, other.WrittenAt)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AppliedAt));
        hash.Add(global::Meteroid.Equality.Hash(Customer));
        hash.Add(global::Meteroid.Equality.Hash(Detail));
        hash.Add(global::Meteroid.Equality.Hash(NoticeOn));
        hash.Add(global::Meteroid.Equality.Hash(NoticeSentAt));
        hash.Add(global::Meteroid.Equality.Hash(Notify));
        hash.Add(global::Meteroid.Equality.Hash(PriceChange));
        hash.Add(global::Meteroid.Equality.Hash(Review));
        hash.Add(global::Meteroid.Equality.Hash(Segment));
        hash.Add(global::Meteroid.Equality.Hash(SegmentReasons));
        hash.Add(global::Meteroid.Equality.Hash(Status));
        hash.Add(global::Meteroid.Equality.Hash(Subscription));
        hash.Add(global::Meteroid.Equality.Hash(Track));
        hash.Add(global::Meteroid.Equality.Hash(WrittenAt));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

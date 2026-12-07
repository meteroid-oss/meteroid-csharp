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
/// The contract term: where it ends and whether it renews.
/// </summary>
public sealed partial record Term
{
    /// <summary>The <c>auto_renew</c> property.</summary>
    [JsonPropertyName("auto_renew")]
    public required bool AutoRenew { get; init; }

    /// <summary>
    /// When it may be cancelled before the term ends: <c>anytime</c>, <c>at_term_end</c> (a lock-in,
    /// ended earlier only with <c>end_term_early</c> on <c>POST …/cancel</c>), or <c>with_fee</c>.
    /// </summary>
    [JsonPropertyName("cancellation")]
    public required TermCancellation Cancellation { get; init; }

    /// <summary>
    /// The last day an opt-out is taken.
    /// </summary>
    [JsonPropertyName("notice_cutoff")]
    public required DateOnly NoticeCutoff { get; init; }

    /// <summary>The <c>notice_days</c> property.</summary>
    [JsonPropertyName("notice_days")]
    public required int NoticeDays { get; init; }

    /// <summary>The <c>renewal_months</c> property.</summary>
    [JsonPropertyName("renewal_months")]
    public required int RenewalMonths { get; init; }

    /// <summary>The <c>term_end</c> property.</summary>
    [JsonPropertyName("term_end")]
    public required DateOnly TermEnd { get; init; }

    /// <summary>The <c>uplift_percent</c> property.</summary>
    [JsonPropertyName("uplift_percent")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public required decimal? UpliftPercent { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(Term? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AutoRenew, other.AutoRenew)
        && global::Meteroid.Equality.Equal(Cancellation, other.Cancellation)
        && global::Meteroid.Equality.Equal(NoticeCutoff, other.NoticeCutoff)
        && global::Meteroid.Equality.Equal(NoticeDays, other.NoticeDays)
        && global::Meteroid.Equality.Equal(RenewalMonths, other.RenewalMonths)
        && global::Meteroid.Equality.Equal(TermEnd, other.TermEnd)
        && global::Meteroid.Equality.Equal(UpliftPercent, other.UpliftPercent)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AutoRenew));
        hash.Add(global::Meteroid.Equality.Hash(Cancellation));
        hash.Add(global::Meteroid.Equality.Hash(NoticeCutoff));
        hash.Add(global::Meteroid.Equality.Hash(NoticeDays));
        hash.Add(global::Meteroid.Equality.Hash(RenewalMonths));
        hash.Add(global::Meteroid.Equality.Hash(TermEnd));
        hash.Add(global::Meteroid.Equality.Hash(UpliftPercent));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

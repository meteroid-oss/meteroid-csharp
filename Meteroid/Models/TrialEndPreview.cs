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
/// What ending a trial today would do, nothing written.
/// </summary>
public sealed partial record TrialEndPreview
{
    /// <summary>
    /// What it would issue today: the opening invoice of a conversion, or what a switch of plan
    /// issues.
    /// </summary>
    [JsonPropertyName("documents")]
    public required IReadOnlyList<Document> Documents { get; init; }

    /// <summary>
    /// The day it would end: today.
    /// </summary>
    [JsonPropertyName("effective_date")]
    public required DateOnly EffectiveDate { get; init; }

    /// <summary>
    /// True when a part of the preview could not be priced and is left out (<c>missing</c> names it).
    /// </summary>
    [JsonPropertyName("incomplete")]
    public required bool Incomplete { get; init; }

    /// <summary>
    /// What is left out, when <c>incomplete</c>.
    /// </summary>
    [JsonPropertyName("missing")]
    public IReadOnlyList<PreviewPart>? Missing { get; init; }

    /// <summary>
    /// Where it would stand: its end action applied today (one awaiting a decision converts).
    /// </summary>
    [JsonPropertyName("status")]
    public required TrialStatus Status { get; init; }

    /// <summary>
    /// The subscription as it would read once its trial ended.
    /// </summary>
    [JsonPropertyName("subscription_after")]
    public required Subscription SubscriptionAfter { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(TrialEndPreview? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Documents, other.Documents)
        && global::Meteroid.Equality.Equal(EffectiveDate, other.EffectiveDate)
        && global::Meteroid.Equality.Equal(Incomplete, other.Incomplete)
        && global::Meteroid.Equality.Equal(Missing, other.Missing)
        && global::Meteroid.Equality.Equal(Status, other.Status)
        && global::Meteroid.Equality.Equal(SubscriptionAfter, other.SubscriptionAfter)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Documents));
        hash.Add(global::Meteroid.Equality.Hash(EffectiveDate));
        hash.Add(global::Meteroid.Equality.Hash(Incomplete));
        hash.Add(global::Meteroid.Equality.Hash(Missing));
        hash.Add(global::Meteroid.Equality.Hash(Status));
        hash.Add(global::Meteroid.Equality.Hash(SubscriptionAfter));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

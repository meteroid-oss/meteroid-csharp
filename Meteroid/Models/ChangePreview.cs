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
/// What a change would do, nothing written.
/// </summary>
public sealed partial record ChangePreview
{
    /// <summary>
    /// Which way it goes.
    /// </summary>
    [JsonPropertyName("direction")]
    public required Direction Direction { get; init; }

    /// <summary>
    /// The documents it would issue: the invoice and credit note when it applies, the renewal
    /// under it.
    /// </summary>
    [JsonPropertyName("documents")]
    public required IReadOnlyList<Document> Documents { get; init; }

    /// <summary>
    /// A cancellation ending its contract term early: what that bills. Absent otherwise.
    /// </summary>
    [JsonPropertyName("early_termination")]
    public EarlyTermination? EarlyTermination { get; init; }

    /// <summary>
    /// The day it would take effect.
    /// </summary>
    [JsonPropertyName("effective_date")]
    public required DateOnly EffectiveDate { get; init; }

    /// <summary>
    /// True when a part of the preview could not be priced and is left out (<c>missing</c> names
    /// it): <c>documents</c> then never reads as the change billing nothing.
    /// </summary>
    [JsonPropertyName("incomplete")]
    public required bool Incomplete { get; init; }

    /// <summary>
    /// What is left out, when <c>incomplete</c>.
    /// </summary>
    [JsonPropertyName("missing")]
    public IReadOnlyList<PreviewPart>? Missing { get; init; }

    /// <summary>
    /// The subscription as it would read once the change is in force: its plan and option,
    /// charges, add-ons, quantities, levels, minimum and MRR.
    /// </summary>
    [JsonPropertyName("subscription_after")]
    public required Subscription SubscriptionAfter { get; init; }

    /// <summary>
    /// What the change does to the subscription's timeline (its phases, dated add-ons and
    /// discounts, renewal), when one follows it: each written again over the change.
    /// </summary>
    [JsonPropertyName("timeline")]
    public TimelineEffect? Timeline { get; init; }

    /// <summary>
    /// When it takes effect, as asked or as its rules decide.
    /// </summary>
    [JsonPropertyName("when")]
    public required WhenType When { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(ChangePreview? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Direction, other.Direction)
        && global::Meteroid.Equality.Equal(Documents, other.Documents)
        && global::Meteroid.Equality.Equal(EarlyTermination, other.EarlyTermination)
        && global::Meteroid.Equality.Equal(EffectiveDate, other.EffectiveDate)
        && global::Meteroid.Equality.Equal(Incomplete, other.Incomplete)
        && global::Meteroid.Equality.Equal(Missing, other.Missing)
        && global::Meteroid.Equality.Equal(SubscriptionAfter, other.SubscriptionAfter)
        && global::Meteroid.Equality.Equal(Timeline, other.Timeline)
        && global::Meteroid.Equality.Equal(When, other.When)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Direction));
        hash.Add(global::Meteroid.Equality.Hash(Documents));
        hash.Add(global::Meteroid.Equality.Hash(EarlyTermination));
        hash.Add(global::Meteroid.Equality.Hash(EffectiveDate));
        hash.Add(global::Meteroid.Equality.Hash(Incomplete));
        hash.Add(global::Meteroid.Equality.Hash(Missing));
        hash.Add(global::Meteroid.Equality.Hash(SubscriptionAfter));
        hash.Add(global::Meteroid.Equality.Hash(Timeline));
        hash.Add(global::Meteroid.Equality.Hash(When));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

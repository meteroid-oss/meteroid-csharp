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
/// How many of its subscriptions stand where.
/// </summary>
public sealed partial record RolloutCounts
{
    /// <summary>The <c>applied</c> property.</summary>
    [JsonPropertyName("applied")]
    public required long Applied { get; init; }

    /// <summary>The <c>blocked</c> property.</summary>
    [JsonPropertyName("blocked")]
    public required long Blocked { get; init; }

    /// <summary>The <c>changed</c> property.</summary>
    [JsonPropertyName("changed")]
    public required long Changed { get; init; }

    /// <summary>The <c>failed</c> property.</summary>
    [JsonPropertyName("failed")]
    public required long Failed { get; init; }

    /// <summary>The <c>left_out</c> property.</summary>
    [JsonPropertyName("left_out")]
    public required long LeftOut { get; init; }

    /// <summary>The <c>notices_sent</c> property.</summary>
    [JsonPropertyName("notices_sent")]
    public required long NoticesSent { get; init; }

    /// <summary>
    /// Being prepared, on its current settings.
    /// </summary>
    [JsonPropertyName("preparing")]
    public required long Preparing { get; init; }

    /// <summary>The <c>ready</c> property.</summary>
    [JsonPropertyName("ready")]
    public required long Ready { get; init; }

    /// <summary>The <c>sales_led</c> property.</summary>
    [JsonPropertyName("sales_led")]
    public required long SalesLed { get; init; }

    /// <summary>The <c>self_serve</c> property.</summary>
    [JsonPropertyName("self_serve")]
    public required long SelfServe { get; init; }

    /// <summary>The <c>superseded</c> property.</summary>
    [JsonPropertyName("superseded")]
    public required long Superseded { get; init; }

    /// <summary>
    /// Ready, waiting for their owner's decision.
    /// </summary>
    [JsonPropertyName("to_review")]
    public required long ToReview { get; init; }

    /// <summary>The <c>total</c> property.</summary>
    [JsonPropertyName("total")]
    public required long Total { get; init; }

    /// <summary>The <c>withdrawn</c> property.</summary>
    [JsonPropertyName("withdrawn")]
    public required long Withdrawn { get; init; }

    /// <summary>The <c>written</c> property.</summary>
    [JsonPropertyName("written")]
    public required long Written { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(RolloutCounts? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Applied, other.Applied)
        && global::Meteroid.Equality.Equal(Blocked, other.Blocked)
        && global::Meteroid.Equality.Equal(Changed, other.Changed)
        && global::Meteroid.Equality.Equal(Failed, other.Failed)
        && global::Meteroid.Equality.Equal(LeftOut, other.LeftOut)
        && global::Meteroid.Equality.Equal(NoticesSent, other.NoticesSent)
        && global::Meteroid.Equality.Equal(Preparing, other.Preparing)
        && global::Meteroid.Equality.Equal(Ready, other.Ready)
        && global::Meteroid.Equality.Equal(SalesLed, other.SalesLed)
        && global::Meteroid.Equality.Equal(SelfServe, other.SelfServe)
        && global::Meteroid.Equality.Equal(Superseded, other.Superseded)
        && global::Meteroid.Equality.Equal(ToReview, other.ToReview)
        && global::Meteroid.Equality.Equal(Total, other.Total)
        && global::Meteroid.Equality.Equal(Withdrawn, other.Withdrawn)
        && global::Meteroid.Equality.Equal(Written, other.Written)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Applied));
        hash.Add(global::Meteroid.Equality.Hash(Blocked));
        hash.Add(global::Meteroid.Equality.Hash(Changed));
        hash.Add(global::Meteroid.Equality.Hash(Failed));
        hash.Add(global::Meteroid.Equality.Hash(LeftOut));
        hash.Add(global::Meteroid.Equality.Hash(NoticesSent));
        hash.Add(global::Meteroid.Equality.Hash(Preparing));
        hash.Add(global::Meteroid.Equality.Hash(Ready));
        hash.Add(global::Meteroid.Equality.Hash(SalesLed));
        hash.Add(global::Meteroid.Equality.Hash(SelfServe));
        hash.Add(global::Meteroid.Equality.Hash(Superseded));
        hash.Add(global::Meteroid.Equality.Hash(ToReview));
        hash.Add(global::Meteroid.Equality.Hash(Total));
        hash.Add(global::Meteroid.Equality.Hash(Withdrawn));
        hash.Add(global::Meteroid.Equality.Hash(Written));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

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
/// An add-on for a window, or one of the subscription's given an end.
/// </summary>
public sealed partial record TimelineOpAddAddOnVariant
{
    /// <summary>
    /// By its id or its code.
    /// </summary>
    [JsonPropertyName("add_on")]
    public required string AddOn { get; init; }

    /// <summary>
    /// <c>remove</c> when left out.
    /// </summary>
    [JsonPropertyName("at_end")]
    public AddOnEndInput? AtEnd { get; init; }

    /// <summary>
    /// Exclusive.
    /// </summary>
    [JsonPropertyName("end_date")]
    public required DateOnly EndDate { get; init; }

    /// <summary>The <c>free</c> property.</summary>
    [JsonPropertyName("free")]
    public bool? Free { get; init; }

    /// <summary>The <c>label</c> property.</summary>
    [JsonPropertyName("label")]
    public string? Label { get; init; }

    /// <summary>The <c>prorated</c> property.</summary>
    [JsonPropertyName("prorated")]
    public bool? Prorated { get; init; }

    /// <summary>The <c>quantity</c> property.</summary>
    [JsonPropertyName("quantity")]
    public int? Quantity { get; init; }

    /// <summary>The <c>reason</c> property.</summary>
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    /// <summary>The <c>start_date</c> property.</summary>
    [JsonPropertyName("start_date")]
    public required DateOnly StartDate { get; init; }

    /// <summary>
    /// One of the subscription's add-ons to end at <c>end_date</c>, instead of a new one.
    /// </summary>
    [JsonPropertyName("subscription_add_on")]
    public string? SubscriptionAddOn { get; init; }

    /// <summary>The <c>type</c> property.</summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = "add_add_on";

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(TimelineOpAddAddOnVariant? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AddOn, other.AddOn)
        && global::Meteroid.Equality.Equal(AtEnd, other.AtEnd)
        && global::Meteroid.Equality.Equal(EndDate, other.EndDate)
        && global::Meteroid.Equality.Equal(Free, other.Free)
        && global::Meteroid.Equality.Equal(Label, other.Label)
        && global::Meteroid.Equality.Equal(Prorated, other.Prorated)
        && global::Meteroid.Equality.Equal(Quantity, other.Quantity)
        && global::Meteroid.Equality.Equal(Reason, other.Reason)
        && global::Meteroid.Equality.Equal(StartDate, other.StartDate)
        && global::Meteroid.Equality.Equal(SubscriptionAddOn, other.SubscriptionAddOn)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AddOn));
        hash.Add(global::Meteroid.Equality.Hash(AtEnd));
        hash.Add(global::Meteroid.Equality.Hash(EndDate));
        hash.Add(global::Meteroid.Equality.Hash(Free));
        hash.Add(global::Meteroid.Equality.Hash(Label));
        hash.Add(global::Meteroid.Equality.Hash(Prorated));
        hash.Add(global::Meteroid.Equality.Hash(Quantity));
        hash.Add(global::Meteroid.Equality.Hash(Reason));
        hash.Add(global::Meteroid.Equality.Hash(StartDate));
        hash.Add(global::Meteroid.Equality.Hash(SubscriptionAddOn));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

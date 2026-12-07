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
/// An add-on grant on the subscription.
/// </summary>
public sealed partial record SubscriptionAddOnGrant
{
    /// <summary>The <c>add_on</c> property.</summary>
    [JsonPropertyName("add_on")]
    public required AddOnRef AddOn { get; init; }

    /// <summary>The <c>applied_at</c> property.</summary>
    [JsonPropertyName("applied_at")]
    public required DateTimeOffset AppliedAt { get; init; }

    /// <summary>The <c>at_end</c> property.</summary>
    [JsonPropertyName("at_end")]
    public required AddOnEnd AtEnd { get; init; }

    /// <summary>The <c>dates</c> property.</summary>
    [JsonPropertyName("dates")]
    public required GrantDates Dates { get; init; }

    /// <summary>
    /// The offer's grant.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>The <c>quantity</c> property.</summary>
    [JsonPropertyName("quantity")]
    public required int Quantity { get; init; }

    /// <summary>The <c>source</c> property.</summary>
    [JsonPropertyName("source")]
    public required OfferGrantSource Source { get; init; }

    /// <summary>The <c>status</c> property.</summary>
    [JsonPropertyName("status")]
    public required SubscriptionGrantStatus Status { get; init; }

    /// <summary>
    /// The add-on given; null once withdrawn before it started.
    /// </summary>
    [JsonPropertyName("subscription_add_on")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public required string? SubscriptionAddOn { get; init; }

    /// <summary>
    /// <c>add_on</c>: names this variant of <c>SubscriptionGrant</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = "add_on";

    /// <summary>The <c>window</c> property.</summary>
    [JsonPropertyName("window")]
    public required OfferGrantWindow Window { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(SubscriptionAddOnGrant? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AddOn, other.AddOn)
        && global::Meteroid.Equality.Equal(AppliedAt, other.AppliedAt)
        && global::Meteroid.Equality.Equal(AtEnd, other.AtEnd)
        && global::Meteroid.Equality.Equal(Dates, other.Dates)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(Quantity, other.Quantity)
        && global::Meteroid.Equality.Equal(Source, other.Source)
        && global::Meteroid.Equality.Equal(Status, other.Status)
        && global::Meteroid.Equality.Equal(SubscriptionAddOn, other.SubscriptionAddOn)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(Window, other.Window)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AddOn));
        hash.Add(global::Meteroid.Equality.Hash(AppliedAt));
        hash.Add(global::Meteroid.Equality.Hash(AtEnd));
        hash.Add(global::Meteroid.Equality.Hash(Dates));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(Quantity));
        hash.Add(global::Meteroid.Equality.Hash(Source));
        hash.Add(global::Meteroid.Equality.Hash(Status));
        hash.Add(global::Meteroid.Equality.Hash(SubscriptionAddOn));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(Window));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

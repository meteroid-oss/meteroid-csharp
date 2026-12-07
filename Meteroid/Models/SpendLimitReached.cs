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
/// A spend limit whose usage charges reached its amount (Enterprise edition).
/// </summary>
public sealed partial record SpendLimitReached
{
    /// <summary>The <c>action</c> property.</summary>
    [JsonPropertyName("action")]
    public required string Action { get; init; }

    /// <summary>
    /// In minor units of <c>currency</c>.
    /// </summary>
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    /// <summary>The <c>currency</c> property.</summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    /// <summary>The <c>id</c> property.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    /// When the earliest current billing period ends.
    /// </summary>
    [JsonPropertyName("resets_at")]
    public DateOnly? ResetsAt { get; init; }

    /// <summary>The <c>set_by</c> property.</summary>
    [JsonPropertyName("set_by")]
    public required string SetBy { get; init; }

    /// <summary>
    /// Usage charges of the current billing periods, in minor units.
    /// </summary>
    [JsonPropertyName("spend")]
    public required long Spend { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(SpendLimitReached? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Action, other.Action)
        && global::Meteroid.Equality.Equal(Amount, other.Amount)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(ResetsAt, other.ResetsAt)
        && global::Meteroid.Equality.Equal(SetBy, other.SetBy)
        && global::Meteroid.Equality.Equal(Spend, other.Spend)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Action));
        hash.Add(global::Meteroid.Equality.Hash(Amount));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(ResetsAt));
        hash.Add(global::Meteroid.Equality.Hash(SetBy));
        hash.Add(global::Meteroid.Equality.Hash(Spend));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

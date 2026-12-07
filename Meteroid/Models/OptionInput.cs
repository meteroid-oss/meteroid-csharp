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
/// An option of a draft: one way of buying the version ("Monthly", "Annual"), its prices named
/// by its <c>alias</c>. 20 a version at most.
/// </summary>
public sealed partial record OptionInput
{
    /// <summary>
    /// Lowercase letters, digits, <c>-</c> and <c>_</c>; the name's slug when left out. Keep an option's
    /// alias from one version to the next: subscriptions name their option by it.
    /// </summary>
    [JsonPropertyName("alias")]
    public string? Alias { get; init; }

    /// <summary>
    /// One option at most; the first is the default when none says so.
    /// </summary>
    [JsonPropertyName("default")]
    public bool? Default { get; init; }

    /// <summary>
    /// Sold when named, never advertised (off the pricing page and the portal); the default
    /// option is never hidden.
    /// </summary>
    [JsonPropertyName("hidden")]
    public bool? Hidden { get; init; }

    /// <summary>
    /// What a buyer reads, 1 to 255 characters.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(OptionInput? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Alias, other.Alias)
        && global::Meteroid.Equality.Equal(Default, other.Default)
        && global::Meteroid.Equality.Equal(Hidden, other.Hidden)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Alias));
        hash.Add(global::Meteroid.Equality.Hash(Default));
        hash.Add(global::Meteroid.Equality.Hash(Hidden));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

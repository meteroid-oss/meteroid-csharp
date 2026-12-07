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
/// A resource type to create.
/// </summary>
public sealed partial record CreateResourceType
{
    /// <summary>
    /// Each attribute with its closed list of values; none when left out.
    /// </summary>
    [JsonPropertyName("attributes")]
    public IReadOnlyDictionary<string, IReadOnlyList<string>>? Attributes { get; init; }

    /// <summary>
    /// Lowercase letters, digits and underscores (<c>site</c>); immutable.
    /// </summary>
    [JsonPropertyName("code")]
    public required string Code { get; init; }

    /// <summary>
    /// At least one, the canonical first (<c>["site_id", "website_id"]</c>). A key another type holds
    /// is <c>409 code_taken</c> at <c>/keys</c>.
    /// </summary>
    [JsonPropertyName("keys")]
    public required IReadOnlyList<string> Keys { get; init; }

    /// <summary>
    /// What one is called (<c>Site</c>), 1 to 255 characters.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// What several are called (<c>Sites</c>).
    /// </summary>
    [JsonPropertyName("plural_name")]
    public required string PluralName { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CreateResourceType? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Attributes, other.Attributes)
        && global::Meteroid.Equality.Equal(Code, other.Code)
        && global::Meteroid.Equality.Equal(Keys, other.Keys)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(PluralName, other.PluralName)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Attributes));
        hash.Add(global::Meteroid.Equality.Hash(Code));
        hash.Add(global::Meteroid.Equality.Hash(Keys));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(PluralName));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

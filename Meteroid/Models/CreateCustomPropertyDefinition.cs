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
/// A custom property to define.
/// </summary>
public sealed partial record CreateCustomPropertyDefinition
{
    /// <summary>
    /// What a value is checked against, beside its type; only the fields of the type are read.
    /// </summary>
    [JsonPropertyName("config")]
    public CustomPropertyConfig? Config { get; init; }

    /// <summary>
    /// The value a resource created without one gets, of the property's type.
    /// </summary>
    [JsonPropertyName("default_value")]
    public JsonNode? DefaultValue { get; init; }

    /// <summary>
    /// What the property is for.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Where the dashboard shows it, lowest first; 0 by default.
    /// </summary>
    [JsonPropertyName("display_order")]
    public int? DisplayOrder { get; init; }

    /// <summary>
    /// The resource it applies to; immutable.
    /// </summary>
    [JsonPropertyName("entity_type")]
    public required CustomPropertyEntity EntityType { get; init; }

    /// <summary>
    /// Letters, digits and <c>_</c>, at most 128; immutable.
    /// </summary>
    [JsonPropertyName("key")]
    public required string Key { get; init; }

    /// <summary>
    /// The property's name, as the dashboard shows it.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// A resource of its type is refused without a value; <c>false</c> by default.
    /// </summary>
    [JsonPropertyName("required")]
    public bool? Required { get; init; }

    /// <summary>
    /// What its value is; immutable.
    /// </summary>
    [JsonPropertyName("type")]
    public required CustomPropertyType Type { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CreateCustomPropertyDefinition? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Config, other.Config)
        && global::Meteroid.Equality.Equal(DefaultValue, other.DefaultValue)
        && global::Meteroid.Equality.Equal(Description, other.Description)
        && global::Meteroid.Equality.Equal(DisplayOrder, other.DisplayOrder)
        && global::Meteroid.Equality.Equal(EntityType, other.EntityType)
        && global::Meteroid.Equality.Equal(Key, other.Key)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(Required, other.Required)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Config));
        hash.Add(global::Meteroid.Equality.Hash(DefaultValue));
        hash.Add(global::Meteroid.Equality.Hash(Description));
        hash.Add(global::Meteroid.Equality.Hash(DisplayOrder));
        hash.Add(global::Meteroid.Equality.Hash(EntityType));
        hash.Add(global::Meteroid.Equality.Hash(Key));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(Required));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

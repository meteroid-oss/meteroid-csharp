// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>The <c>CreateFeatureRequest</c> object.</summary>
public sealed partial record CreateFeatureRequest
{
    /// <summary>
    /// Unique key used to reference this feature in your code. Cannot be changed after creation.
    /// </summary>
    [JsonPropertyName("code")]
    public required string Code { get; init; }

    /// <summary>The <c>description</c> property.</summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Feature-level (default) entitlement, applied to all subscriptions as the lowest-priority.
    /// </summary>
    [JsonPropertyName("entitlement")]
    public EntitlementValue? Entitlement { get; init; }

    /// <summary>
    /// Deprecated: send <c>kind</c>. <c>METERED</c> is a <c>LIMIT</c> counted from events, a <c>CONFIG</c> boolean is
    /// <c>BOOLEAN</c>, any other <c>CONFIG</c> a <c>VALUE</c> (<c>MAP</c> is <c>JSON</c>). With <c>kind</c>, both must agree.
    /// </summary>
    [JsonPropertyName("feature_type")]
    public FeatureType? FeatureType { get; init; }

    /// <summary>
    /// Fixed at creation. Required, unless the deprecated <c>feature_type</c> is sent.
    /// </summary>
    [JsonPropertyName("kind")]
    public FeatureKind? Kind { get; init; }

    /// <summary>
    /// The resource type the feature applies per (<c>rty_…</c>). Omit for the customer.
    /// </summary>
    [JsonPropertyName("level")]
    public string? Level { get; init; }

    /// <summary>
    /// <c>LIMIT</c> only.
    /// </summary>
    [JsonPropertyName("limit")]
    public FeatureLimitSpec? Limit { get; init; }

    /// <summary>The <c>name</c> property.</summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// Limits only.
    /// </summary>
    [JsonPropertyName("policy")]
    public FeaturePolicy? Policy { get; init; }

    /// <summary>
    /// Product this feature belongs to. Omit for a tenant-global feature.
    /// </summary>
    [JsonPropertyName("product_id")]
    public string? ProductId { get; init; }

    /// <summary>The <c>unit</c> property.</summary>
    [JsonPropertyName("unit")]
    public string? Unit { get; init; }

    /// <summary>
    /// <c>VALUE</c> only.
    /// </summary>
    [JsonPropertyName("value")]
    public FeatureValueSpec? Value { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CreateFeatureRequest? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Code, other.Code)
        && global::Meteroid.Equality.Equal(Description, other.Description)
        && global::Meteroid.Equality.Equal(Entitlement, other.Entitlement)
        && global::Meteroid.Equality.Equal(FeatureType, other.FeatureType)
        && global::Meteroid.Equality.Equal(Kind, other.Kind)
        && global::Meteroid.Equality.Equal(Level, other.Level)
        && global::Meteroid.Equality.Equal(Limit, other.Limit)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(Policy, other.Policy)
        && global::Meteroid.Equality.Equal(ProductId, other.ProductId)
        && global::Meteroid.Equality.Equal(Unit, other.Unit)
        && global::Meteroid.Equality.Equal(Value, other.Value)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Code));
        hash.Add(global::Meteroid.Equality.Hash(Description));
        hash.Add(global::Meteroid.Equality.Hash(Entitlement));
        hash.Add(global::Meteroid.Equality.Hash(FeatureType));
        hash.Add(global::Meteroid.Equality.Hash(Kind));
        hash.Add(global::Meteroid.Equality.Hash(Level));
        hash.Add(global::Meteroid.Equality.Hash(Limit));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(Policy));
        hash.Add(global::Meteroid.Equality.Hash(ProductId));
        hash.Add(global::Meteroid.Equality.Hash(Unit));
        hash.Add(global::Meteroid.Equality.Hash(Value));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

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
/// What a check asks. <c>explain</c> and <c>current_count</c> take a secret key.
/// </summary>
public sealed partial record CheckEntitlement
{
    /// <summary>
    /// Attributes of the resource, <c>{"site.environment": "staging"}</c>, for rows with a
    /// <c>condition</c>; a stored resource's own values win.
    /// </summary>
    [JsonPropertyName("attributes")]
    public IReadOnlyDictionary<string, string>? Attributes { get; init; }

    /// <summary>
    /// A limit counted by your app: the count to check, instead of the last one reported.
    /// </summary>
    [JsonPropertyName("current_count")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? CurrentCount { get; init; }

    /// <summary>
    /// Adds how each level's value was made (<c>explain</c> on each level).
    /// </summary>
    [JsonPropertyName("explain")]
    public bool? Explain { get; init; }

    /// <summary>
    /// The feature, by code or id.
    /// </summary>
    [JsonPropertyName("feature")]
    public required string Feature { get; init; }

    /// <summary>
    /// The units about to be used; 1 by default. <c>0</c> asks whether the customer is still within
    /// the limit: refused once usage is already past a limit that refuses, as a credit balance
    /// below 0 is.
    /// </summary>
    [JsonPropertyName("requested")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Requested { get; init; }

    /// <summary>
    /// The resource the use is for, stored or not: <c>{"id": "res_…"}</c>, or
    /// <c>{"type": "site", "key": "s1"}</c>. Left out: the customer as a whole.
    /// </summary>
    [JsonPropertyName("resource")]
    public ResourceName? Resource { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CheckEntitlement? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Attributes, other.Attributes)
        && global::Meteroid.Equality.Equal(CurrentCount, other.CurrentCount)
        && global::Meteroid.Equality.Equal(Explain, other.Explain)
        && global::Meteroid.Equality.Equal(Feature, other.Feature)
        && global::Meteroid.Equality.Equal(Requested, other.Requested)
        && global::Meteroid.Equality.Equal(Resource, other.Resource)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Attributes));
        hash.Add(global::Meteroid.Equality.Hash(CurrentCount));
        hash.Add(global::Meteroid.Equality.Hash(Explain));
        hash.Add(global::Meteroid.Equality.Hash(Feature));
        hash.Add(global::Meteroid.Equality.Hash(Requested));
        hash.Add(global::Meteroid.Equality.Hash(Resource));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

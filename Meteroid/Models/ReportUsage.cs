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
/// A count your app reports for a limit it counts: <c>set</c> the count, or <c>add</c> to it (negative to
/// remove), for the customer or for one resource.
/// </summary>
public sealed partial record ReportUsage
{
    /// <summary>
    /// A change of the count.
    /// </summary>
    [JsonPropertyName("add")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Add { get; init; }

    /// <summary>
    /// When the count was true; the time received by default.
    /// </summary>
    [JsonPropertyName("at")]
    public DateTimeOffset? At { get; init; }

    /// <summary>
    /// The resource counted, stored or not: <c>{"id": …}</c>, or <c>{"type": …, "key": …}</c>. Left out:
    /// the customer as a whole.
    /// </summary>
    [JsonPropertyName("resource")]
    public ResourceName? Resource { get; init; }

    /// <summary>
    /// The count now, not negative.
    /// </summary>
    [JsonPropertyName("set")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? Set { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(ReportUsage? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Add, other.Add)
        && global::Meteroid.Equality.Equal(At, other.At)
        && global::Meteroid.Equality.Equal(Resource, other.Resource)
        && global::Meteroid.Equality.Equal(Set, other.Set)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Add));
        hash.Add(global::Meteroid.Equality.Hash(At));
        hash.Add(global::Meteroid.Equality.Hash(Resource));
        hash.Add(global::Meteroid.Equality.Hash(Set));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

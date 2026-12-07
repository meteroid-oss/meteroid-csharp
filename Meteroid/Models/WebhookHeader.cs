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
/// A header sent with every delivery. A sensitive one never reads its value back: <c>set</c> says
/// whether it has one.
/// </summary>
public sealed partial record WebhookHeader
{
    /// <summary>
    /// The header's name, as sent.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// Write-only: its value is stored encrypted and never read back.
    /// </summary>
    [JsonPropertyName("sensitive")]
    public required bool Sensitive { get; init; }

    /// <summary>
    /// Whether it has a value. A sensitive header without one keeps the endpoint from being
    /// enabled (<c>needs_setup</c>).
    /// </summary>
    [JsonPropertyName("set")]
    public required bool Set { get; init; }

    /// <summary>
    /// Its value; absent on a sensitive header.
    /// </summary>
    [JsonPropertyName("value")]
    public string? Value { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(WebhookHeader? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(Sensitive, other.Sensitive)
        && global::Meteroid.Equality.Equal(Set, other.Set)
        && global::Meteroid.Equality.Equal(Value, other.Value)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(Sensitive));
        hash.Add(global::Meteroid.Equality.Hash(Set));
        hash.Add(global::Meteroid.Equality.Hash(Value));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

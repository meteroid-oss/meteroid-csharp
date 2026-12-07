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
/// The sign-up plan a new customer starts on, in its currency (else the plan's): the plan a
/// product family's self-serve journey names, free or starting with a trial.
/// </summary>
public sealed partial record SignupInput
{
    /// <summary>
    /// The level of each usage-levels charge of the sign-up plan, by product code, as the usage
    /// it includes: <c>{"api": "125000"}</c>. The lowest when left out.
    /// </summary>
    [JsonPropertyName("levels")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public IReadOnlyDictionary<string, decimal>? Levels { get; init; }

    /// <summary>
    /// The product family, by id or code. Left out, the only family with a sign-up plan; refused
    /// when several have one, or none.
    /// </summary>
    [JsonPropertyName("product_family")]
    public string? ProductFamily { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(SignupInput? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Levels, other.Levels)
        && global::Meteroid.Equality.Equal(ProductFamily, other.ProductFamily)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Levels));
        hash.Add(global::Meteroid.Equality.Hash(ProductFamily));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

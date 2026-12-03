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
/// BT-34 / BT-49 — where a party receives e-invoices.
/// </summary>
public sealed partial record ElectronicAddress
{
    /// <summary>
    /// CEF EAS scheme: <c>0225</c> for the French e-invoicing directory, <c>0088</c> for a GLN,
    /// <c>EM</c> for an email.
    /// </summary>
    [JsonPropertyName("scheme")]
    public required string Scheme { get; init; }

    /// <summary>
    /// The address under the scheme. For <c>0225</c>: the SIREN, optionally followed by
    /// <c>_</c>-separated parts such as a SIRET and a routing code.
    /// </summary>
    [JsonPropertyName("value")]
    public required string Value { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(ElectronicAddress? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Scheme, other.Scheme)
        && global::Meteroid.Equality.Equal(Value, other.Value)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Scheme));
        hash.Add(global::Meteroid.Equality.Hash(Value));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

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
/// The files of an issued document.
/// </summary>
public sealed partial record DocumentFiles
{
    /// <summary>
    /// The PDF is ready: <c>GET …/pdf</c>. Generated after the document is issued, so not at once.
    /// </summary>
    [JsonPropertyName("pdf")]
    public required bool Pdf { get; init; }

    /// <summary>
    /// The structured e-invoice (EN 16931 XML) is ready: <c>GET …/xml</c>.
    /// </summary>
    [JsonPropertyName("xml")]
    public required bool Xml { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(DocumentFiles? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Pdf, other.Pdf)
        && global::Meteroid.Equality.Equal(Xml, other.Xml)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Pdf));
        hash.Add(global::Meteroid.Equality.Hash(Xml));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

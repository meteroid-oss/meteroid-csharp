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
/// What the customer may do from the quote's page; each true when left out. Restricting any
/// needs advanced quoting.
/// </summary>
public sealed partial record CustomerActions
{
    /// <summary>The <c>change_requests</c> property.</summary>
    [JsonPropertyName("change_requests")]
    public bool? ChangeRequests { get; init; }

    /// <summary>The <c>decline</c> property.</summary>
    [JsonPropertyName("decline")]
    public bool? Decline { get; init; }

    /// <summary>The <c>questions</c> property.</summary>
    [JsonPropertyName("questions")]
    public bool? Questions { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CustomerActions? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(ChangeRequests, other.ChangeRequests)
        && global::Meteroid.Equality.Equal(Decline, other.Decline)
        && global::Meteroid.Equality.Equal(Questions, other.Questions)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(ChangeRequests));
        hash.Add(global::Meteroid.Equality.Hash(Decline));
        hash.Add(global::Meteroid.Equality.Hash(Questions));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

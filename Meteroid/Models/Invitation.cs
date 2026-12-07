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
/// Who was invited to onboard an express account, as the platform created it.
/// </summary>
public sealed partial record Invitation
{
    /// <summary>
    /// The organization's country, ISO 3166-1 alpha-2.
    /// </summary>
    [JsonPropertyName("country")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public required string? Country { get; init; }

    /// <summary>
    /// Who is invited to onboard.
    /// </summary>
    [JsonPropertyName("email")]
    public required string Email { get; init; }

    /// <summary>
    /// The organization onboarding creates.
    /// </summary>
    [JsonPropertyName("organization_name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public required string? OrganizationName { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(Invitation? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Country, other.Country)
        && global::Meteroid.Equality.Equal(Email, other.Email)
        && global::Meteroid.Equality.Equal(OrganizationName, other.OrganizationName)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Country));
        hash.Add(global::Meteroid.Equality.Hash(Email));
        hash.Add(global::Meteroid.Equality.Hash(OrganizationName));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

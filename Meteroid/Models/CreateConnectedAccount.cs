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
/// An express account to create, pending until its owner onboards.
/// </summary>
public sealed partial record CreateConnectedAccount
{
    /// <summary>
    /// The organization's country, ISO 3166-1 alpha-2.
    /// </summary>
    [JsonPropertyName("country")]
    public string? Country { get; init; }

    /// <summary>
    /// Who is invited to onboard; a platform has one pending account per email.
    /// </summary>
    [JsonPropertyName("email")]
    public string? Email { get; init; }

    /// <summary>
    /// A JSON object of the platform's own, read back on the account.
    /// </summary>
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, JsonNode>? Metadata { get; init; }

    /// <summary>
    /// <c>express</c> (the platform's API key acts for it) when left out, or <c>full</c> (its owner also
    /// signs in).
    /// </summary>
    [JsonPropertyName("mode")]
    public OnboardingMode? Mode { get; init; }

    /// <summary>
    /// The organization onboarding creates.
    /// </summary>
    [JsonPropertyName("organization_name")]
    public string? OrganizationName { get; init; }

    /// <summary>
    /// Where the onboarding page links back to: an absolute http(s) URL.
    /// </summary>
    [JsonPropertyName("redirect_url")]
    public string? RedirectUrl { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CreateConnectedAccount? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Country, other.Country)
        && global::Meteroid.Equality.Equal(Email, other.Email)
        && global::Meteroid.Equality.Equal(Metadata, other.Metadata)
        && global::Meteroid.Equality.Equal(Mode, other.Mode)
        && global::Meteroid.Equality.Equal(OrganizationName, other.OrganizationName)
        && global::Meteroid.Equality.Equal(RedirectUrl, other.RedirectUrl)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Country));
        hash.Add(global::Meteroid.Equality.Hash(Email));
        hash.Add(global::Meteroid.Equality.Hash(Metadata));
        hash.Add(global::Meteroid.Equality.Hash(Mode));
        hash.Add(global::Meteroid.Equality.Hash(OrganizationName));
        hash.Add(global::Meteroid.Equality.Hash(RedirectUrl));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

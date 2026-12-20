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
/// The token asked for; the body may be left out (a day, every scope).
/// </summary>
public sealed partial record CreatePortalToken
{
    /// <summary>
    /// The attributes it may assert, <c>{"site.environment": "staging"}</c>.
    /// </summary>
    [JsonPropertyName("attributes")]
    public IReadOnlyDictionary<string, string>? Attributes { get; init; }

    /// <summary>
    /// Lifetime in seconds, 60 to 2592000 (30 days); a day by default.
    /// </summary>
    [JsonPropertyName("expires_in")]
    public int? ExpiresIn { get; init; }

    /// <summary>
    /// The one resource a browser holding the token may check and read the entitlements of
    /// (<c>{"id": …}</c> or <c>{"type": …, "key": …}</c>); without it, the customer only.
    /// </summary>
    [JsonPropertyName("resource")]
    public ResourceName? Resource { get; init; }

    /// <summary>
    /// Your page to send the customer back to after a payment provider's own page (adding a card
    /// or a mandate, paying an invoice), with <c>meteroid_status=succeeded|processing|failed|canceled</c>.
    /// A hint for your UI: confirm through the API or a webhook. Without it, the customer stays on
    /// the portal. An embedded portal ignores it: its tab closes and the embed reports the outcome.
    /// </summary>
    [JsonPropertyName("return_url")]
    public string? ReturnUrl { get; init; }

    /// <summary>
    /// Every scope by default; <c>["read"]</c> for a token that only reads, e.g. to gate features in
    /// a browser.
    /// </summary>
    [JsonPropertyName("scopes")]
    public IReadOnlyList<PortalScope>? Scopes { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CreatePortalToken? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Attributes, other.Attributes)
        && global::Meteroid.Equality.Equal(ExpiresIn, other.ExpiresIn)
        && global::Meteroid.Equality.Equal(Resource, other.Resource)
        && global::Meteroid.Equality.Equal(ReturnUrl, other.ReturnUrl)
        && global::Meteroid.Equality.Equal(Scopes, other.Scopes)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Attributes));
        hash.Add(global::Meteroid.Equality.Hash(ExpiresIn));
        hash.Add(global::Meteroid.Equality.Hash(Resource));
        hash.Add(global::Meteroid.Equality.Hash(ReturnUrl));
        hash.Add(global::Meteroid.Equality.Hash(Scopes));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

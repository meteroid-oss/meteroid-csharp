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
/// Where the customer came from. The first touch (<c>source</c> to <c>touched_at</c>) is kept as first
/// written: a later write leaves a recorded touch unchanged. <c>motion</c> and <c>partner</c> take the
/// latest value.
/// </summary>
public sealed partial record Acquisition
{
    /// <summary>
    /// The campaign, as <c>utm_campaign</c>.
    /// </summary>
    [JsonPropertyName("campaign")]
    public string? Campaign { get; init; }

    /// <summary>
    /// The ad or link variant, as <c>utm_content</c>.
    /// </summary>
    [JsonPropertyName("content")]
    public string? Content { get; init; }

    /// <summary>
    /// The first page visited.
    /// </summary>
    [JsonPropertyName("landing_page")]
    public string? LandingPage { get; init; }

    /// <summary>
    /// The channel, as <c>utm_medium</c> (<c>cpc</c>, <c>email</c>).
    /// </summary>
    [JsonPropertyName("medium")]
    public string? Medium { get; init; }

    /// <summary>
    /// Self-serve, sales or partner. Left out, the activation infers it: partner when a partner
    /// is recorded, sales with a quote or when created in the dashboard, self-serve when created
    /// by a checkout, unknown otherwise.
    /// </summary>
    [JsonPropertyName("motion")]
    public AcquisitionMotion? Motion { get; init; }

    /// <summary>
    /// The partner or marketplace that brought the customer.
    /// </summary>
    [JsonPropertyName("partner")]
    public string? Partner { get; init; }

    /// <summary>
    /// The referring URL.
    /// </summary>
    [JsonPropertyName("referrer")]
    public string? Referrer { get; init; }

    /// <summary>
    /// Where the visit came from, as <c>utm_source</c> (<c>google</c>, <c>newsletter</c>).
    /// </summary>
    [JsonPropertyName("source")]
    public string? Source { get; init; }

    /// <summary>
    /// The paid keyword, as <c>utm_term</c>.
    /// </summary>
    [JsonPropertyName("term")]
    public string? Term { get; init; }

    /// <summary>
    /// When the first touch happened (RFC 3339); when it was recorded if left out.
    /// </summary>
    [JsonPropertyName("touched_at")]
    public string? TouchedAt { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(Acquisition? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Campaign, other.Campaign)
        && global::Meteroid.Equality.Equal(Content, other.Content)
        && global::Meteroid.Equality.Equal(LandingPage, other.LandingPage)
        && global::Meteroid.Equality.Equal(Medium, other.Medium)
        && global::Meteroid.Equality.Equal(Motion, other.Motion)
        && global::Meteroid.Equality.Equal(Partner, other.Partner)
        && global::Meteroid.Equality.Equal(Referrer, other.Referrer)
        && global::Meteroid.Equality.Equal(Source, other.Source)
        && global::Meteroid.Equality.Equal(Term, other.Term)
        && global::Meteroid.Equality.Equal(TouchedAt, other.TouchedAt)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Campaign));
        hash.Add(global::Meteroid.Equality.Hash(Content));
        hash.Add(global::Meteroid.Equality.Hash(LandingPage));
        hash.Add(global::Meteroid.Equality.Hash(Medium));
        hash.Add(global::Meteroid.Equality.Hash(Motion));
        hash.Add(global::Meteroid.Equality.Hash(Partner));
        hash.Add(global::Meteroid.Equality.Hash(Referrer));
        hash.Add(global::Meteroid.Equality.Hash(Source));
        hash.Add(global::Meteroid.Equality.Hash(Term));
        hash.Add(global::Meteroid.Equality.Hash(TouchedAt));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

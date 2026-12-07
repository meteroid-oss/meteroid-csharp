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
/// A plan: a price sheet sold in versions. Its live fields (name, description, listing) change
/// in place; what it bills is in its versions, written through a draft and published.
/// </summary>
public sealed partial record Plan
{
    /// <summary>
    /// The number of the version new subscriptions get.
    /// </summary>
    [JsonPropertyName("active_version")]
    public int? ActiveVersion { get; init; }

    /// <summary>
    /// <c>status</c> is <c>archived</c>, as every archivable resource says it.
    /// </summary>
    [JsonPropertyName("archived")]
    public required bool Archived { get; init; }

    /// <summary>
    /// Unique per tenant, immutable; paths take it in place of the id.
    /// </summary>
    [JsonPropertyName("code")]
    public required string Code { get; init; }

    /// <summary>
    /// When the plan was created.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// What the plan is, in the tenant's words.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The product family it is sold in.
    /// </summary>
    [JsonPropertyName("family")]
    public required ProductFamilyRef Family { get; init; }

    /// <summary>
    /// A draft is being written: read it with <c>?version=draft</c>.
    /// </summary>
    [JsonPropertyName("has_draft")]
    public required bool HasDraft { get; init; }

    /// <summary>
    /// The plan's id, <c>plan_…</c>.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    /// How it reads on its family's pricing page and self-serve ladder.
    /// </summary>
    [JsonPropertyName("listing")]
    public required Listing Listing { get; init; }

    /// <summary>
    /// What a buyer reads, on the pricing page, the portal and invoices.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// Its start offer, the same on every version: a trial, grants or both; absent when it has
    /// none.
    /// </summary>
    [JsonPropertyName("offer")]
    public PlanOffer? Offer { get; init; }

    /// <summary>
    /// The resource type its subscriptions are for; none: the customer.
    /// </summary>
    [JsonPropertyName("sold_for")]
    public ResourceTypeRef? SoldFor { get; init; }

    /// <summary>
    /// Draft, active, inactive or archived.
    /// </summary>
    [JsonPropertyName("status")]
    public required PlanStatus Status { get; init; }

    /// <summary>
    /// Standard, free or custom.
    /// </summary>
    [JsonPropertyName("type")]
    public required PlanType Type { get; init; }

    /// <summary>
    /// The version asked (<c>?version=</c>); left out of lists.
    /// </summary>
    [JsonPropertyName("version")]
    public PlanVersion? Version { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(Plan? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(ActiveVersion, other.ActiveVersion)
        && global::Meteroid.Equality.Equal(Archived, other.Archived)
        && global::Meteroid.Equality.Equal(Code, other.Code)
        && global::Meteroid.Equality.Equal(CreatedAt, other.CreatedAt)
        && global::Meteroid.Equality.Equal(Description, other.Description)
        && global::Meteroid.Equality.Equal(Family, other.Family)
        && global::Meteroid.Equality.Equal(HasDraft, other.HasDraft)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(Listing, other.Listing)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(Offer, other.Offer)
        && global::Meteroid.Equality.Equal(SoldFor, other.SoldFor)
        && global::Meteroid.Equality.Equal(Status, other.Status)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(Version, other.Version)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(ActiveVersion));
        hash.Add(global::Meteroid.Equality.Hash(Archived));
        hash.Add(global::Meteroid.Equality.Hash(Code));
        hash.Add(global::Meteroid.Equality.Hash(CreatedAt));
        hash.Add(global::Meteroid.Equality.Hash(Description));
        hash.Add(global::Meteroid.Equality.Hash(Family));
        hash.Add(global::Meteroid.Equality.Hash(HasDraft));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(Listing));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(Offer));
        hash.Add(global::Meteroid.Equality.Hash(SoldFor));
        hash.Add(global::Meteroid.Equality.Hash(Status));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(Version));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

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
/// A value given to a feature by its owner (a plan version, an add-on, a subscription, a
/// customer override or the feature's defaults). Editing a row keeps its id: the edit becomes a
/// new version, and <c>GET /entitlements/{id}/history</c> lists them all.
/// </summary>
public sealed partial record Entitlement
{
    /// <summary>
    /// <c>{"&lt;type&gt;.&lt;attribute&gt;": [values]}</c>: the row applies only where each attribute holds one
    /// of its values.
    /// </summary>
    [JsonPropertyName("condition")]
    public IReadOnlyDictionary<string, IReadOnlyList<string>>? Condition { get; init; }

    /// <summary>
    /// When the row was first written.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// Who wrote this version; absent when it was not recorded.
    /// </summary>
    [JsonPropertyName("created_by")]
    public ChangeActor? CreatedBy { get; init; }

    /// <summary>
    /// A limit counted from credits, in a plan version's or an add-on's list: the credits its
    /// credit charges grant of the unit.
    /// </summary>
    [JsonPropertyName("credits")]
    public GrantedCredits? Credits { get; init; }

    /// <summary>
    /// How the value combines with the rows before it.
    /// </summary>
    [JsonPropertyName("effect")]
    public required EntitlementEffect Effect { get; init; }

    /// <summary>
    /// The feature, by code.
    /// </summary>
    [JsonPropertyName("feature")]
    public required string Feature { get; init; }

    /// <summary>
    /// The row's id, kept by its edits.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    /// Where the value applies. A row written without <c>level</c> reads at its feature's level
    /// (<c>applies_per</c>).
    /// </summary>
    [JsonPropertyName("level")]
    public required LevelKind Level { get; init; }

    /// <summary>
    /// What the row belongs to.
    /// </summary>
    [JsonPropertyName("owner")]
    public required EntitlementOwner Owner { get; init; }

    /// <summary>
    /// A <c>set</c> row's own policy for its limit, in place of the feature's.
    /// </summary>
    [JsonPropertyName("policy")]
    public Policy? Policy { get; init; }

    /// <summary>
    /// A feature's default row: who it reaches.
    /// </summary>
    [JsonPropertyName("reach")]
    public DefaultReach? Reach { get; init; }

    /// <summary>
    /// Why the row was written, as its writer said.
    /// </summary>
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    /// <summary>
    /// A customer's override for one of its stored resources only.
    /// </summary>
    [JsonPropertyName("resource")]
    public ResourceRef? Resource { get; init; }

    /// <summary>
    /// With <c>level: resource_type</c>: the type's code.
    /// </summary>
    [JsonPropertyName("resource_type")]
    public string? ResourceType { get; init; }

    /// <summary>
    /// When this version stopped applying: replaced by an edit, or revoked.
    /// </summary>
    [JsonPropertyName("revoked_at")]
    public DateTimeOffset? RevokedAt { get; init; }

    /// <summary>
    /// Who revoked it, when it was revoked rather than edited.
    /// </summary>
    [JsonPropertyName("revoked_by")]
    public string? RevokedBy { get; init; }

    /// <summary>
    /// When this version was written.
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// When the row starts applying; absent: from its creation.
    /// </summary>
    [JsonPropertyName("valid_from")]
    public DateTimeOffset? ValidFrom { get; init; }

    /// <summary>
    /// When the row stops applying; absent: it does not end.
    /// </summary>
    [JsonPropertyName("valid_until")]
    public DateTimeOffset? ValidUntil { get; init; }

    /// <summary>
    /// What the row gives the feature.
    /// </summary>
    [JsonPropertyName("value")]
    public required EntitlementValue Value { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(Entitlement? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Condition, other.Condition)
        && global::Meteroid.Equality.Equal(CreatedAt, other.CreatedAt)
        && global::Meteroid.Equality.Equal(CreatedBy, other.CreatedBy)
        && global::Meteroid.Equality.Equal(Credits, other.Credits)
        && global::Meteroid.Equality.Equal(Effect, other.Effect)
        && global::Meteroid.Equality.Equal(Feature, other.Feature)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(Level, other.Level)
        && global::Meteroid.Equality.Equal(Owner, other.Owner)
        && global::Meteroid.Equality.Equal(Policy, other.Policy)
        && global::Meteroid.Equality.Equal(Reach, other.Reach)
        && global::Meteroid.Equality.Equal(Reason, other.Reason)
        && global::Meteroid.Equality.Equal(Resource, other.Resource)
        && global::Meteroid.Equality.Equal(ResourceType, other.ResourceType)
        && global::Meteroid.Equality.Equal(RevokedAt, other.RevokedAt)
        && global::Meteroid.Equality.Equal(RevokedBy, other.RevokedBy)
        && global::Meteroid.Equality.Equal(UpdatedAt, other.UpdatedAt)
        && global::Meteroid.Equality.Equal(ValidFrom, other.ValidFrom)
        && global::Meteroid.Equality.Equal(ValidUntil, other.ValidUntil)
        && global::Meteroid.Equality.Equal(Value, other.Value)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Condition));
        hash.Add(global::Meteroid.Equality.Hash(CreatedAt));
        hash.Add(global::Meteroid.Equality.Hash(CreatedBy));
        hash.Add(global::Meteroid.Equality.Hash(Credits));
        hash.Add(global::Meteroid.Equality.Hash(Effect));
        hash.Add(global::Meteroid.Equality.Hash(Feature));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(Level));
        hash.Add(global::Meteroid.Equality.Hash(Owner));
        hash.Add(global::Meteroid.Equality.Hash(Policy));
        hash.Add(global::Meteroid.Equality.Hash(Reach));
        hash.Add(global::Meteroid.Equality.Hash(Reason));
        hash.Add(global::Meteroid.Equality.Hash(Resource));
        hash.Add(global::Meteroid.Equality.Hash(ResourceType));
        hash.Add(global::Meteroid.Equality.Hash(RevokedAt));
        hash.Add(global::Meteroid.Equality.Hash(RevokedBy));
        hash.Add(global::Meteroid.Equality.Hash(UpdatedAt));
        hash.Add(global::Meteroid.Equality.Hash(ValidFrom));
        hash.Add(global::Meteroid.Equality.Hash(ValidUntil));
        hash.Add(global::Meteroid.Equality.Hash(Value));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

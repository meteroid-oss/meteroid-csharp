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
/// A row written on its owner. A row read back can be sent as is: its read-only fields are
/// ignored.
/// </summary>
public sealed partial record EntitlementInput
{
    /// <summary>
    /// <c>{"&lt;type&gt;.&lt;attribute&gt;": [values]}</c>: the row applies only where each attribute holds one
    /// of its values.
    /// </summary>
    [JsonPropertyName("condition")]
    public IReadOnlyDictionary<string, IReadOnlyList<string>>? Condition { get; init; }

    /// <summary>
    /// Read-only: ignored.
    /// </summary>
    [JsonPropertyName("created_at")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// Read-only: ignored.
    /// </summary>
    [JsonPropertyName("created_by")]
    public ChangeActor? CreatedBy { get; init; }

    /// <summary>
    /// Read-only: ignored. Credits are set on the credit charges.
    /// </summary>
    [JsonPropertyName("credits")]
    public GrantedCredits? Credits { get; init; }

    /// <summary>
    /// Left out, the owner's usual one: <c>set</c> on a feature's defaults, a plan version and a
    /// subscription; <c>add</c> on an add-on bought in several instances, <c>raise_to</c> on another
    /// add-on and on a customer override.
    /// </summary>
    [JsonPropertyName("effect")]
    public EntitlementEffect? Effect { get; init; }

    /// <summary>
    /// The feature, by code or id.
    /// </summary>
    [JsonPropertyName("feature")]
    public required string Feature { get; init; }

    /// <summary>
    /// Read-only: ignored.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// Left out, the feature's level: per resource of its <c>applies_per</c> type, else the customer.
    /// Set it for a value at another level, e.g. a cap across all sites on a feature per site;
    /// an on/off feature takes none.
    /// </summary>
    [JsonPropertyName("level")]
    public LevelKind? Level { get; init; }

    /// <summary>
    /// Read-only: ignored.
    /// </summary>
    [JsonPropertyName("owner")]
    public EntitlementOwner? Owner { get; init; }

    /// <summary>
    /// A limit's <c>set</c> row only.
    /// </summary>
    [JsonPropertyName("policy")]
    public Policy? Policy { get; init; }

    /// <summary>
    /// A feature's default row only: who it reaches. Left out, <c>held</c>.
    /// </summary>
    [JsonPropertyName("reach")]
    public DefaultReach? Reach { get; init; }

    /// <summary>
    /// Why the row is written, kept with it; 4,096 characters at most.
    /// </summary>
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    /// <summary>
    /// With <c>level: resource_type</c>: the type, by code or id.
    /// </summary>
    [JsonPropertyName("resource_type")]
    public string? ResourceType { get; init; }

    /// <summary>
    /// Read-only: ignored.
    /// </summary>
    [JsonPropertyName("revoked_at")]
    public DateTimeOffset? RevokedAt { get; init; }

    /// <summary>
    /// Read-only: ignored.
    /// </summary>
    [JsonPropertyName("revoked_by")]
    public string? RevokedBy { get; init; }

    /// <summary>
    /// Read-only: ignored.
    /// </summary>
    [JsonPropertyName("updated_at")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// When the row starts applying; from its creation when left out.
    /// </summary>
    [JsonPropertyName("valid_from")]
    public DateTimeOffset? ValidFrom { get; init; }

    /// <summary>
    /// When the row stops applying; it does not end when left out.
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
    public bool Equals(EntitlementInput? other) =>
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

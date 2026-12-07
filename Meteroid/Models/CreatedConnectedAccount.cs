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
/// The account created, pending, with the link its owner onboards with.
/// </summary>
public sealed partial record CreatedConnectedAccount
{
    /// <summary>
    /// The organization the account is, once onboarded.
    /// </summary>
    [JsonPropertyName("connected_organization")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public required string? ConnectedOrganization { get; init; }

    /// <summary>
    /// An express account's tenant. A standard account's tenant is named per request
    /// (<c>x-meteroid-tenant</c>), its first one by default.
    /// </summary>
    [JsonPropertyName("connected_tenant")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public required string? ConnectedTenant { get; init; }

    /// <summary>The <c>created_at</c> property.</summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>The <c>id</c> property.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    /// An express account's invitation; none for a standard account.
    /// </summary>
    [JsonPropertyName("invitation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public required Invitation? Invitation { get; init; }

    /// <summary>
    /// The platform's own JSON object.
    /// </summary>
    [JsonPropertyName("metadata")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public required IReadOnlyDictionary<string, JsonNode>? Metadata { get; init; }

    /// <summary>
    /// Null until the account is onboarded.
    /// </summary>
    [JsonPropertyName("onboarding_completed_at")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public required DateTimeOffset? OnboardingCompletedAt { get; init; }

    /// <summary>
    /// <c>express</c>: the platform's API key acts for it, no user signs in; <c>full</c>: its owner also
    /// signs in.
    /// </summary>
    [JsonPropertyName("onboarding_mode")]
    public required OnboardingMode OnboardingMode { get; init; }

    /// <summary>
    /// The customer the platform bills the account as, in the platform's own tenant.
    /// </summary>
    [JsonPropertyName("platform_customer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public required CustomerRef? PlatformCustomer { get; init; }

    /// <summary>
    /// When it was disconnected; none while connected.
    /// </summary>
    [JsonPropertyName("revoked_at")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public required DateTimeOffset? RevokedAt { get; init; }

    /// <summary>
    /// <c>pending</c> until onboarded, <c>active</c> while the platform may act for it, <c>revoked</c> once
    /// disconnected, <c>suspended</c> while access is suspended.
    /// </summary>
    [JsonPropertyName("status")]
    public required ConnectionStatus Status { get; init; }

    /// <summary>
    /// <c>express</c>: created and onboarded by the platform; <c>standard</c>: an organization that
    /// authorized the platform through OAuth.
    /// </summary>
    [JsonPropertyName("type")]
    public required ConnectionType Type { get; init; }

    /// <summary>
    /// The link its owner onboards with, answered this once.
    /// </summary>
    [JsonPropertyName("onboarding_link")]
    public required OnboardingLink OnboardingLink { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CreatedConnectedAccount? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(ConnectedOrganization, other.ConnectedOrganization)
        && global::Meteroid.Equality.Equal(ConnectedTenant, other.ConnectedTenant)
        && global::Meteroid.Equality.Equal(CreatedAt, other.CreatedAt)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(Invitation, other.Invitation)
        && global::Meteroid.Equality.Equal(Metadata, other.Metadata)
        && global::Meteroid.Equality.Equal(OnboardingCompletedAt, other.OnboardingCompletedAt)
        && global::Meteroid.Equality.Equal(OnboardingMode, other.OnboardingMode)
        && global::Meteroid.Equality.Equal(PlatformCustomer, other.PlatformCustomer)
        && global::Meteroid.Equality.Equal(RevokedAt, other.RevokedAt)
        && global::Meteroid.Equality.Equal(Status, other.Status)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(OnboardingLink, other.OnboardingLink)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(ConnectedOrganization));
        hash.Add(global::Meteroid.Equality.Hash(ConnectedTenant));
        hash.Add(global::Meteroid.Equality.Hash(CreatedAt));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(Invitation));
        hash.Add(global::Meteroid.Equality.Hash(Metadata));
        hash.Add(global::Meteroid.Equality.Hash(OnboardingCompletedAt));
        hash.Add(global::Meteroid.Equality.Hash(OnboardingMode));
        hash.Add(global::Meteroid.Equality.Hash(PlatformCustomer));
        hash.Add(global::Meteroid.Equality.Hash(RevokedAt));
        hash.Add(global::Meteroid.Equality.Hash(Status));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(OnboardingLink));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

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
/// The license issued, with what delivers it: its activation code (online, ephemeral) or the
/// signed license (offline).
/// </summary>
public sealed partial record IssuedLicenseResponse
{
    /// <summary>
    /// Issued automatically for a subscription to a plan that issues licenses.
    /// </summary>
    [JsonPropertyName("auto_issued")]
    public required bool AutoIssued { get; init; }

    /// <summary>The <c>created_at</c> property.</summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>The <c>customer</c> property.</summary>
    [JsonPropertyName("customer")]
    public required CustomerRef Customer { get; init; }

    /// <summary>
    /// How it reaches its installation.
    /// </summary>
    [JsonPropertyName("delivery")]
    public required LicenseDelivery Delivery { get; init; }

    /// <summary>
    /// Ephemeral: the lifetime of the license each activation gets.
    /// </summary>
    [JsonPropertyName("ephemeral_hours")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public required int? EphemeralHours { get; init; }

    /// <summary>
    /// Whether the activation code can still be read: until activation or revocation (an
    /// ephemeral license's, until revoked).
    /// </summary>
    [JsonPropertyName("has_activation_code")]
    public required bool HasActivationCode { get; init; }

    /// <summary>The <c>id</c> property.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    /// The installation the license is bound to, once activated or when signed for one.
    /// </summary>
    [JsonPropertyName("instance_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public required string? InstanceId { get; init; }

    /// <summary>
    /// When the installation last refreshed it; none before.
    /// </summary>
    [JsonPropertyName("last_refreshed_at")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public required DateTimeOffset? LastRefreshedAt { get; init; }

    /// <summary>
    /// Signed into the license as is.
    /// </summary>
    [JsonPropertyName("metadata")]
    public required IReadOnlyDictionary<string, string> Metadata { get; init; }

    /// <summary>
    /// Null while not revoked.
    /// </summary>
    [JsonPropertyName("revoked_at")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public required DateTimeOffset? RevokedAt { get; init; }

    /// <summary>
    /// Revoked to stop at once: the installation drops its license on its next refresh instead
    /// of keeping it until it expires.
    /// </summary>
    [JsonPropertyName("revoked_immediately")]
    public required bool RevokedImmediately { get; init; }

    /// <summary>The <c>status</c> property.</summary>
    [JsonPropertyName("status")]
    public required LicenseStatus Status { get; init; }

    /// <summary>
    /// The subscription it is renewed with and carries the plan's entitlements of; none for a
    /// license issued to the customer alone.
    /// </summary>
    [JsonPropertyName("subscription")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public required SubscriptionRef? Subscription { get; init; }

    /// <summary>
    /// Online: the lifetime of each token the installation refreshes. Offline: the lifetime it
    /// was signed with.
    /// </summary>
    [JsonPropertyName("validity_days")]
    public required int ValidityDays { get; init; }

    /// <summary>
    /// Online: the one-time code the customer enters in their installation. Ephemeral: the
    /// reusable code, e.g. a CI secret.
    /// </summary>
    [JsonPropertyName("activation_code")]
    public string? ActivationCode { get; init; }

    /// <summary>
    /// Offline: the signed license (a JWT) to install.
    /// </summary>
    [JsonPropertyName("offline_license")]
    public string? OfflineLicense { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(IssuedLicenseResponse? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AutoIssued, other.AutoIssued)
        && global::Meteroid.Equality.Equal(CreatedAt, other.CreatedAt)
        && global::Meteroid.Equality.Equal(Customer, other.Customer)
        && global::Meteroid.Equality.Equal(Delivery, other.Delivery)
        && global::Meteroid.Equality.Equal(EphemeralHours, other.EphemeralHours)
        && global::Meteroid.Equality.Equal(HasActivationCode, other.HasActivationCode)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(InstanceId, other.InstanceId)
        && global::Meteroid.Equality.Equal(LastRefreshedAt, other.LastRefreshedAt)
        && global::Meteroid.Equality.Equal(Metadata, other.Metadata)
        && global::Meteroid.Equality.Equal(RevokedAt, other.RevokedAt)
        && global::Meteroid.Equality.Equal(RevokedImmediately, other.RevokedImmediately)
        && global::Meteroid.Equality.Equal(Status, other.Status)
        && global::Meteroid.Equality.Equal(Subscription, other.Subscription)
        && global::Meteroid.Equality.Equal(ValidityDays, other.ValidityDays)
        && global::Meteroid.Equality.Equal(ActivationCode, other.ActivationCode)
        && global::Meteroid.Equality.Equal(OfflineLicense, other.OfflineLicense)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AutoIssued));
        hash.Add(global::Meteroid.Equality.Hash(CreatedAt));
        hash.Add(global::Meteroid.Equality.Hash(Customer));
        hash.Add(global::Meteroid.Equality.Hash(Delivery));
        hash.Add(global::Meteroid.Equality.Hash(EphemeralHours));
        hash.Add(global::Meteroid.Equality.Hash(HasActivationCode));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(InstanceId));
        hash.Add(global::Meteroid.Equality.Hash(LastRefreshedAt));
        hash.Add(global::Meteroid.Equality.Hash(Metadata));
        hash.Add(global::Meteroid.Equality.Hash(RevokedAt));
        hash.Add(global::Meteroid.Equality.Hash(RevokedImmediately));
        hash.Add(global::Meteroid.Equality.Hash(Status));
        hash.Add(global::Meteroid.Equality.Hash(Subscription));
        hash.Add(global::Meteroid.Equality.Hash(ValidityDays));
        hash.Add(global::Meteroid.Equality.Hash(ActivationCode));
        hash.Add(global::Meteroid.Equality.Hash(OfflineLicense));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

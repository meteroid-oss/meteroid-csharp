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
/// The instance's license as the process that answered holds it: a license stored by another
/// process reaches every process within seconds, so a test harness polls it here.
/// </summary>
public sealed partial record MeLicense
{
    /// <summary>The <c>condition</c> property.</summary>
    [JsonPropertyName("condition")]
    public required LicenseCondition Condition { get; init; }

    /// <summary>
    /// The codes of the features it enables.
    /// </summary>
    [JsonPropertyName("entitlements")]
    public required IReadOnlyList<string> Entitlements { get; init; }

    /// <summary>
    /// Signed for one activation of a reusable code, for a few hours, never renewed.
    /// </summary>
    [JsonPropertyName("ephemeral")]
    public required bool Ephemeral { get; init; }

    /// <summary>The <c>expires_at</c> property.</summary>
    [JsonPropertyName("expires_at")]
    public DateTimeOffset? ExpiresAt { get; init; }

    /// <summary>
    /// Signed before entitlements: it grants every feature, listed or not.
    /// </summary>
    [JsonPropertyName("grants_all")]
    public required bool GrantsAll { get; init; }

    /// <summary>
    /// The license's id, while licensed.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// For dev and staging use only: no Production tenant.
    /// </summary>
    [JsonPropertyName("non_production")]
    public required bool NonProduction { get; init; }

    /// <summary>
    /// A non-production license grants nothing while a Production tenant exists.
    /// </summary>
    [JsonPropertyName("suspended_by_production_tenant")]
    public required bool SuspendedByProductionTenant { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(MeLicense? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Condition, other.Condition)
        && global::Meteroid.Equality.Equal(Entitlements, other.Entitlements)
        && global::Meteroid.Equality.Equal(Ephemeral, other.Ephemeral)
        && global::Meteroid.Equality.Equal(ExpiresAt, other.ExpiresAt)
        && global::Meteroid.Equality.Equal(GrantsAll, other.GrantsAll)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(NonProduction, other.NonProduction)
        && global::Meteroid.Equality.Equal(SuspendedByProductionTenant, other.SuspendedByProductionTenant)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Condition));
        hash.Add(global::Meteroid.Equality.Hash(Entitlements));
        hash.Add(global::Meteroid.Equality.Hash(Ephemeral));
        hash.Add(global::Meteroid.Equality.Hash(ExpiresAt));
        hash.Add(global::Meteroid.Equality.Hash(GrantsAll));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(NonProduction));
        hash.Add(global::Meteroid.Equality.Hash(SuspendedByProductionTenant));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

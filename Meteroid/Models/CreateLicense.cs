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
/// A license to issue to a customer.
/// </summary>
public sealed partial record CreateLicense
{
    /// <summary>
    /// The customer, by id or external id.
    /// </summary>
    [JsonPropertyName("customer")]
    public string? Customer { get; init; }

    /// <summary>
    /// <c>online</c> when left out.
    /// </summary>
    [JsonPropertyName("delivery")]
    public LicenseDelivery? Delivery { get; init; }

    /// <summary>
    /// Ephemeral only, and required: each activation's lifetime, 1 to 24 hours.
    /// </summary>
    [JsonPropertyName("ephemeral_hours")]
    public int? EphemeralHours { get; init; }

    /// <summary>
    /// Offline only: the installation's id as it reports it, up to 255 characters without
    /// spaces. The license names it and stays bound to it; without one it is bound to none.
    /// </summary>
    [JsonPropertyName("instance_id")]
    public string? InstanceId { get; init; }

    /// <summary>
    /// Signed into the license as is, for the licensed software to read: at most 20 entries,
    /// keys of 1 to 64 characters among <c>a-z</c>, <c>0-9</c>, <c>_</c>, <c>.</c> and <c>-</c>, values up to 256
    /// characters. Reserved: <c>environment</c> only takes <c>non_production</c>.
    /// </summary>
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, string>? Metadata { get; init; }

    /// <summary>
    /// One of the customer's subscriptions, by id or external id: the license is renewed while
    /// it is paid and carries its plan's entitlements. It must entitle the customer (active or
    /// in trial).
    /// </summary>
    [JsonPropertyName("subscription")]
    public string? Subscription { get; init; }

    /// <summary>
    /// Online: each token's lifetime, 1 to 31 days, 7 by default. Offline: the license's, 1 to
    /// 400 days, 365 by default. Not for an ephemeral license.
    /// </summary>
    [JsonPropertyName("validity_days")]
    public int? ValidityDays { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CreateLicense? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Customer, other.Customer)
        && global::Meteroid.Equality.Equal(Delivery, other.Delivery)
        && global::Meteroid.Equality.Equal(EphemeralHours, other.EphemeralHours)
        && global::Meteroid.Equality.Equal(InstanceId, other.InstanceId)
        && global::Meteroid.Equality.Equal(Metadata, other.Metadata)
        && global::Meteroid.Equality.Equal(Subscription, other.Subscription)
        && global::Meteroid.Equality.Equal(ValidityDays, other.ValidityDays)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Customer));
        hash.Add(global::Meteroid.Equality.Hash(Delivery));
        hash.Add(global::Meteroid.Equality.Hash(EphemeralHours));
        hash.Add(global::Meteroid.Equality.Hash(InstanceId));
        hash.Add(global::Meteroid.Equality.Hash(Metadata));
        hash.Add(global::Meteroid.Equality.Hash(Subscription));
        hash.Add(global::Meteroid.Equality.Hash(ValidityDays));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

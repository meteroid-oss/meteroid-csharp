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
/// How the customer portal treats the subscription: its own portal policy, if any, and the
/// actions it sets over the policy it follows.
/// </summary>
public sealed partial record SubscriptionPortal
{
    /// <summary>
    /// What the customer may do in the portal, every action: its policy with <c>actions</c> over it.
    /// Answered by the single read (<c>GET /subscriptions/{id_or_external_id}</c>) only.
    /// </summary>
    [JsonPropertyName("access")]
    public PortalActions? Access { get; init; }

    /// <summary>
    /// The actions it sets over the policy; the others are as the policy sets them.
    /// </summary>
    [JsonPropertyName("actions")]
    public required PortalActions Actions { get; init; }

    /// <summary>
    /// Its own portal policy, <c>ppol_…</c>; null when it follows its plan's default.
    /// </summary>
    [JsonPropertyName("policy_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public required string? PolicyId { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(SubscriptionPortal? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Access, other.Access)
        && global::Meteroid.Equality.Equal(Actions, other.Actions)
        && global::Meteroid.Equality.Equal(PolicyId, other.PolicyId)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Access));
        hash.Add(global::Meteroid.Equality.Hash(Actions));
        hash.Add(global::Meteroid.Equality.Hash(PolicyId));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

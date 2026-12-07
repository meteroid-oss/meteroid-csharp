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
/// How the customer portal treats a new subscription (a plan feature).
/// </summary>
public sealed partial record SubscriptionPortalInput
{
    /// <summary>
    /// Actions set for this subscription over the policy it follows; an action left out is as
    /// the policy sets it.
    /// </summary>
    [JsonPropertyName("actions")]
    public PortalActions? Actions { get; init; }

    /// <summary>
    /// A portal policy of yours, <c>ppol_…</c>, in place of its plan's default; the plan's default
    /// when left out.
    /// </summary>
    [JsonPropertyName("policy_id")]
    public string? PolicyId { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(SubscriptionPortalInput? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Actions, other.Actions)
        && global::Meteroid.Equality.Equal(PolicyId, other.PolicyId)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Actions));
        hash.Add(global::Meteroid.Equality.Hash(PolicyId));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

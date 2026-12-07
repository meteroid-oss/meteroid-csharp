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
/// A change waiting for its date.
/// </summary>
public sealed partial record ScheduledChange
{
    /// <summary>
    /// What an amendment adds and removes.
    /// </summary>
    [JsonPropertyName("amendment")]
    public AmendmentSummary? Amendment { get; init; }

    /// <summary>
    /// The day it takes effect.
    /// </summary>
    [JsonPropertyName("effective_date")]
    public required DateOnly EffectiveDate { get; init; }

    /// <summary>
    /// The scheduled change's id, as a change made answers it in <c>scheduled_change</c>.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    /// Asked by the customer, from the portal, rather than by the tenant.
    /// </summary>
    [JsonPropertyName("initiated_by_customer")]
    public required bool InitiatedByCustomer { get; init; }

    /// <summary>
    /// The plan a plan change moves to.
    /// </summary>
    [JsonPropertyName("plan")]
    public PlanRef? Plan { get; init; }

    /// <summary>
    /// A cancellation's reason.
    /// </summary>
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    /// <summary>
    /// What it does.
    /// </summary>
    [JsonPropertyName("type")]
    public required ScheduledChangeType Type { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(ScheduledChange? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Amendment, other.Amendment)
        && global::Meteroid.Equality.Equal(EffectiveDate, other.EffectiveDate)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(InitiatedByCustomer, other.InitiatedByCustomer)
        && global::Meteroid.Equality.Equal(Plan, other.Plan)
        && global::Meteroid.Equality.Equal(Reason, other.Reason)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Amendment));
        hash.Add(global::Meteroid.Equality.Hash(EffectiveDate));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(InitiatedByCustomer));
        hash.Add(global::Meteroid.Equality.Hash(Plan));
        hash.Add(global::Meteroid.Equality.Hash(Reason));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

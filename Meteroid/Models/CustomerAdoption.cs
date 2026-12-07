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
/// Where the customer stands.
/// </summary>
public sealed partial record CustomerAdoption
{
    /// <summary>The <c>activated_at</c> property.</summary>
    [JsonPropertyName("activated_at")]
    public string? ActivatedAt { get; init; }

    /// <summary>
    /// The step your definition calls Activated.
    /// </summary>
    [JsonPropertyName("activated_step")]
    public required string ActivatedStep { get; init; }

    /// <summary>
    /// When the states were last computed; absent before the first pass.
    /// </summary>
    [JsonPropertyName("computed_at")]
    public string? ComputedAt { get; init; }

    /// <summary>
    /// The definition the state was computed under; 0 is the default one.
    /// </summary>
    [JsonPropertyName("definition_version")]
    public required int DefinitionVersion { get; init; }

    /// <summary>The <c>first_paid_at</c> property.</summary>
    [JsonPropertyName("first_paid_at")]
    public string? FirstPaidAt { get; init; }

    /// <summary>The <c>milestones</c> property.</summary>
    [JsonPropertyName("milestones")]
    public required IReadOnlyList<AdoptionMilestone> Milestones { get; init; }

    /// <summary>
    /// The step the customer has not reached.
    /// </summary>
    [JsonPropertyName("next_step")]
    public string? NextStep { get; init; }

    /// <summary>
    /// The last step reached.
    /// </summary>
    [JsonPropertyName("stage")]
    public string? Stage { get; init; }

    /// <summary>
    /// <c>payment_failed</c>, <c>invoice_overdue</c>, <c>checkout_abandoned</c>, <c>signed_not_billing</c>,
    /// <c>quote_idle</c>, <c>no_usage</c> or <c>no_progress</c>, when stalled.
    /// </summary>
    [JsonPropertyName("stall_reason")]
    public string? StallReason { get; init; }

    /// <summary>The <c>stalled_since</c> property.</summary>
    [JsonPropertyName("stalled_since")]
    public string? StalledSince { get; init; }

    /// <summary>
    /// <c>in_progress</c>, <c>stalled</c> or <c>completed</c>; absent until it is first computed (hourly).
    /// </summary>
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CustomerAdoption? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(ActivatedAt, other.ActivatedAt)
        && global::Meteroid.Equality.Equal(ActivatedStep, other.ActivatedStep)
        && global::Meteroid.Equality.Equal(ComputedAt, other.ComputedAt)
        && global::Meteroid.Equality.Equal(DefinitionVersion, other.DefinitionVersion)
        && global::Meteroid.Equality.Equal(FirstPaidAt, other.FirstPaidAt)
        && global::Meteroid.Equality.Equal(Milestones, other.Milestones)
        && global::Meteroid.Equality.Equal(NextStep, other.NextStep)
        && global::Meteroid.Equality.Equal(Stage, other.Stage)
        && global::Meteroid.Equality.Equal(StallReason, other.StallReason)
        && global::Meteroid.Equality.Equal(StalledSince, other.StalledSince)
        && global::Meteroid.Equality.Equal(Status, other.Status)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(ActivatedAt));
        hash.Add(global::Meteroid.Equality.Hash(ActivatedStep));
        hash.Add(global::Meteroid.Equality.Hash(ComputedAt));
        hash.Add(global::Meteroid.Equality.Hash(DefinitionVersion));
        hash.Add(global::Meteroid.Equality.Hash(FirstPaidAt));
        hash.Add(global::Meteroid.Equality.Hash(Milestones));
        hash.Add(global::Meteroid.Equality.Hash(NextStep));
        hash.Add(global::Meteroid.Equality.Hash(Stage));
        hash.Add(global::Meteroid.Equality.Hash(StallReason));
        hash.Add(global::Meteroid.Equality.Hash(StalledSince));
        hash.Add(global::Meteroid.Equality.Hash(Status));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

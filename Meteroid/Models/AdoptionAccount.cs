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
/// One customer on its way to its first payment.
/// </summary>
public sealed partial record AdoptionAccount
{
    /// <summary>The <c>activated_at</c> property.</summary>
    [JsonPropertyName("activated_at")]
    public string? ActivatedAt { get; init; }

    /// <summary>
    /// 12 × MRR in the reporting currency; absent without an exchange rate.
    /// </summary>
    [JsonPropertyName("arr")]
    public Money? Arr { get; init; }

    /// <summary>The <c>campaign</c> property.</summary>
    [JsonPropertyName("campaign")]
    public string? Campaign { get; init; }

    /// <summary>
    /// When the customer was created: the start of its activation.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }

    /// <summary>The <c>customer</c> property.</summary>
    [JsonPropertyName("customer")]
    public required string Customer { get; init; }

    /// <summary>
    /// Since the stall, else since the last step.
    /// </summary>
    [JsonPropertyName("days_stuck")]
    public required int DaysStuck { get; init; }

    /// <summary>The <c>external_id</c> property.</summary>
    [JsonPropertyName("external_id")]
    public string? ExternalId { get; init; }

    /// <summary>The <c>first_paid_at</c> property.</summary>
    [JsonPropertyName("first_paid_at")]
    public string? FirstPaidAt { get; init; }

    /// <summary>
    /// <c>self_serve</c>, <c>sales</c> or <c>partner</c>; when none is recorded, inferred from a partner, then a
    /// quote or a creation in the dashboard, then a creation by a checkout; else <c>unknown</c>.
    /// </summary>
    [JsonPropertyName("motion")]
    public required string Motion { get; init; }

    /// <summary>
    /// Contracted MRR of its live subscriptions, in its own currency.
    /// </summary>
    [JsonPropertyName("mrr")]
    public required Money Mrr { get; init; }

    /// <summary>The <c>name</c> property.</summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>The <c>next_step</c> property.</summary>
    [JsonPropertyName("next_step")]
    public string? NextStep { get; init; }

    /// <summary>The <c>owner</c> property.</summary>
    [JsonPropertyName("owner")]
    public NamedRef? Owner { get; init; }

    /// <summary>The <c>partner</c> property.</summary>
    [JsonPropertyName("partner")]
    public string? Partner { get; init; }

    /// <summary>
    /// The plan of its current subscription.
    /// </summary>
    [JsonPropertyName("plan")]
    public NamedRef? Plan { get; init; }

    /// <summary>The <c>source</c> property.</summary>
    [JsonPropertyName("source")]
    public string? Source { get; init; }

    /// <summary>The <c>stage</c> property.</summary>
    [JsonPropertyName("stage")]
    public string? Stage { get; init; }

    /// <summary>The <c>stall_reason</c> property.</summary>
    [JsonPropertyName("stall_reason")]
    public string? StallReason { get; init; }

    /// <summary>The <c>status</c> property.</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>
    /// Finalized invoices not yet paid, in its own currency.
    /// </summary>
    [JsonPropertyName("unpaid")]
    public required Money Unpaid { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(AdoptionAccount? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(ActivatedAt, other.ActivatedAt)
        && global::Meteroid.Equality.Equal(Arr, other.Arr)
        && global::Meteroid.Equality.Equal(Campaign, other.Campaign)
        && global::Meteroid.Equality.Equal(CreatedAt, other.CreatedAt)
        && global::Meteroid.Equality.Equal(Customer, other.Customer)
        && global::Meteroid.Equality.Equal(DaysStuck, other.DaysStuck)
        && global::Meteroid.Equality.Equal(ExternalId, other.ExternalId)
        && global::Meteroid.Equality.Equal(FirstPaidAt, other.FirstPaidAt)
        && global::Meteroid.Equality.Equal(Motion, other.Motion)
        && global::Meteroid.Equality.Equal(Mrr, other.Mrr)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(NextStep, other.NextStep)
        && global::Meteroid.Equality.Equal(Owner, other.Owner)
        && global::Meteroid.Equality.Equal(Partner, other.Partner)
        && global::Meteroid.Equality.Equal(Plan, other.Plan)
        && global::Meteroid.Equality.Equal(Source, other.Source)
        && global::Meteroid.Equality.Equal(Stage, other.Stage)
        && global::Meteroid.Equality.Equal(StallReason, other.StallReason)
        && global::Meteroid.Equality.Equal(Status, other.Status)
        && global::Meteroid.Equality.Equal(Unpaid, other.Unpaid)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(ActivatedAt));
        hash.Add(global::Meteroid.Equality.Hash(Arr));
        hash.Add(global::Meteroid.Equality.Hash(Campaign));
        hash.Add(global::Meteroid.Equality.Hash(CreatedAt));
        hash.Add(global::Meteroid.Equality.Hash(Customer));
        hash.Add(global::Meteroid.Equality.Hash(DaysStuck));
        hash.Add(global::Meteroid.Equality.Hash(ExternalId));
        hash.Add(global::Meteroid.Equality.Hash(FirstPaidAt));
        hash.Add(global::Meteroid.Equality.Hash(Motion));
        hash.Add(global::Meteroid.Equality.Hash(Mrr));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(NextStep));
        hash.Add(global::Meteroid.Equality.Hash(Owner));
        hash.Add(global::Meteroid.Equality.Hash(Partner));
        hash.Add(global::Meteroid.Equality.Hash(Plan));
        hash.Add(global::Meteroid.Equality.Hash(Source));
        hash.Add(global::Meteroid.Equality.Hash(Stage));
        hash.Add(global::Meteroid.Equality.Hash(StallReason));
        hash.Add(global::Meteroid.Equality.Hash(Status));
        hash.Add(global::Meteroid.Equality.Hash(Unpaid));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

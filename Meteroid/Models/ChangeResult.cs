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
/// A change made.
/// </summary>
public sealed partial record ChangeResult
{
    /// <summary>
    /// The invoice whose payment applies a <c>pending_payment</c> change.
    /// </summary>
    [JsonPropertyName("awaiting_payment")]
    public InvoiceRef? AwaitingPayment { get; init; }

    /// <summary>
    /// The checkout selling a <c>checkout_required</c> change.
    /// </summary>
    [JsonPropertyName("checkout")]
    public ChangeCheckout? Checkout { get; init; }

    /// <summary>
    /// Credit notes the change issued.
    /// </summary>
    [JsonPropertyName("credit_notes")]
    public required IReadOnlyList<CreditNoteRef> CreditNotes { get; init; }

    /// <summary>
    /// The day it took or takes effect.
    /// </summary>
    [JsonPropertyName("effective_date")]
    public required DateOnly EffectiveDate { get; init; }

    /// <summary>
    /// Invoices the change issued.
    /// </summary>
    [JsonPropertyName("invoices")]
    public required IReadOnlyList<InvoiceRef> Invoices { get; init; }

    /// <summary>
    /// The scheduled change, revocable until its date.
    /// </summary>
    [JsonPropertyName("scheduled_change")]
    public string? ScheduledChange { get; init; }

    /// <summary>
    /// Where the change stands.
    /// </summary>
    [JsonPropertyName("status")]
    public required ChangeStatus Status { get; init; }

    /// <summary>
    /// The subscription once changed; left out when it cannot be read back in v2 (data API v2
    /// does not express, read with API v1): the change is made all the same.
    /// </summary>
    [JsonPropertyName("subscription")]
    public Subscription? Subscription { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(ChangeResult? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AwaitingPayment, other.AwaitingPayment)
        && global::Meteroid.Equality.Equal(Checkout, other.Checkout)
        && global::Meteroid.Equality.Equal(CreditNotes, other.CreditNotes)
        && global::Meteroid.Equality.Equal(EffectiveDate, other.EffectiveDate)
        && global::Meteroid.Equality.Equal(Invoices, other.Invoices)
        && global::Meteroid.Equality.Equal(ScheduledChange, other.ScheduledChange)
        && global::Meteroid.Equality.Equal(Status, other.Status)
        && global::Meteroid.Equality.Equal(Subscription, other.Subscription)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AwaitingPayment));
        hash.Add(global::Meteroid.Equality.Hash(Checkout));
        hash.Add(global::Meteroid.Equality.Hash(CreditNotes));
        hash.Add(global::Meteroid.Equality.Hash(EffectiveDate));
        hash.Add(global::Meteroid.Equality.Hash(Invoices));
        hash.Add(global::Meteroid.Equality.Hash(ScheduledChange));
        hash.Add(global::Meteroid.Equality.Hash(Status));
        hash.Add(global::Meteroid.Equality.Hash(Subscription));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

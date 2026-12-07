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
/// A payment of the invoice, or a refund from one.
/// </summary>
public sealed partial record InvoicePayment
{
    /// <summary>
    /// In minor units.
    /// </summary>
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    /// <summary>
    /// Of <c>amount_reversed</c>, what disputes took, in minor units: the invoice stays paid.
    /// </summary>
    [JsonPropertyName("amount_disputed")]
    public required long AmountDisputed { get; init; }

    /// <summary>
    /// Given back voluntarily, in minor units: the invoice stays paid, the refund's credit note
    /// reduces it.
    /// </summary>
    [JsonPropertyName("amount_refunded")]
    public required long AmountRefunded { get; init; }

    /// <summary>
    /// Clawed back (chargeback, recall, lost dispute), in minor units.
    /// </summary>
    [JsonPropertyName("amount_reversed")]
    public required long AmountReversed { get; init; }

    /// <summary>
    /// The credit note a refund was drawn against.
    /// </summary>
    [JsonPropertyName("credit_note")]
    public CreditNoteRef? CreditNote { get; init; }

    /// <summary>
    /// ISO 4217, the invoice's.
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    /// <summary>
    /// Why it failed.
    /// </summary>
    [JsonPropertyName("error")]
    public string? Error { get; init; }

    /// <summary>
    /// The payment's id: <c>POST /invoices/{id}/payments/{payment_id}/reverse</c> names it.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    /// When the provider processed it, or when a payment recorded by hand was received; absent
    /// while it is not processed.
    /// </summary>
    [JsonPropertyName("processed_at")]
    public DateTimeOffset? ProcessedAt { get; init; }

    /// <summary>
    /// The provider's id of it, or the reference a payment recorded by hand was given.
    /// </summary>
    [JsonPropertyName("reference")]
    public string? Reference { get; init; }

    /// <summary>
    /// A refund's payment: the payment it gives money back from.
    /// </summary>
    [JsonPropertyName("refunds_payment")]
    public string? RefundsPayment { get; init; }

    /// <summary>
    /// Why it was clawed back; absent on a payment never reversed.
    /// </summary>
    [JsonPropertyName("reversal_kind")]
    public ReversalKind? ReversalKind { get; init; }

    /// <summary>
    /// The reason given when it was reversed.
    /// </summary>
    [JsonPropertyName("reversal_reason")]
    public string? ReversalReason { get; init; }

    /// <summary>
    /// Where it is.
    /// </summary>
    [JsonPropertyName("status")]
    public required PaymentState Status { get; init; }

    /// <summary>
    /// A payment, or a refund from one.
    /// </summary>
    [JsonPropertyName("type")]
    public required PaymentType Type { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(InvoicePayment? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Amount, other.Amount)
        && global::Meteroid.Equality.Equal(AmountDisputed, other.AmountDisputed)
        && global::Meteroid.Equality.Equal(AmountRefunded, other.AmountRefunded)
        && global::Meteroid.Equality.Equal(AmountReversed, other.AmountReversed)
        && global::Meteroid.Equality.Equal(CreditNote, other.CreditNote)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(Error, other.Error)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(ProcessedAt, other.ProcessedAt)
        && global::Meteroid.Equality.Equal(Reference, other.Reference)
        && global::Meteroid.Equality.Equal(RefundsPayment, other.RefundsPayment)
        && global::Meteroid.Equality.Equal(ReversalKind, other.ReversalKind)
        && global::Meteroid.Equality.Equal(ReversalReason, other.ReversalReason)
        && global::Meteroid.Equality.Equal(Status, other.Status)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Amount));
        hash.Add(global::Meteroid.Equality.Hash(AmountDisputed));
        hash.Add(global::Meteroid.Equality.Hash(AmountRefunded));
        hash.Add(global::Meteroid.Equality.Hash(AmountReversed));
        hash.Add(global::Meteroid.Equality.Hash(CreditNote));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(Error));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(ProcessedAt));
        hash.Add(global::Meteroid.Equality.Hash(Reference));
        hash.Add(global::Meteroid.Equality.Hash(RefundsPayment));
        hash.Add(global::Meteroid.Equality.Hash(ReversalKind));
        hash.Add(global::Meteroid.Equality.Hash(ReversalReason));
        hash.Add(global::Meteroid.Equality.Hash(Status));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

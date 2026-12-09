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
/// A credit note, its amounts in minor units of its currency and negative, as it gives back.
/// Lists carry what the note itself holds; <c>lines</c> are read on a single one.
/// </summary>
public sealed partial record CreditNote
{
    /// <summary>
    /// When it was created.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// Of the total, what went to the customer's credit balance (positive).
    /// </summary>
    [JsonPropertyName("credited")]
    public required long Credited { get; init; }

    /// <summary>
    /// ISO 4217, its invoice's.
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    /// <summary>
    /// Values of the tenant's credit note properties, by key.
    /// </summary>
    [JsonPropertyName("custom_properties")]
    public required IReadOnlyDictionary<string, JsonNode> CustomProperties { get; init; }

    /// <summary>
    /// The customer credited.
    /// </summary>
    [JsonPropertyName("customer")]
    public required CustomerRef Customer { get; init; }

    /// <summary>
    /// The customer as the note prints it.
    /// </summary>
    [JsonPropertyName("customer_details")]
    public required DocumentCustomer CustomerDetails { get; init; }

    /// <summary>
    /// Of the total, the invoice's debt it cancelled (positive).
    /// </summary>
    [JsonPropertyName("debt_cancelled")]
    public required long DebtCancelled { get; init; }

    /// <summary>
    /// Whether the structured e-invoice was produced; none when e-invoicing was off.
    /// </summary>
    [JsonPropertyName("einvoicing_status")]
    public EInvoicingStatus? EinvoicingStatus { get; init; }

    /// <summary>
    /// Which of its files (PDF, e-invoice XML) are ready to download.
    /// </summary>
    [JsonPropertyName("files")]
    public required DocumentFiles Files { get; init; }

    /// <summary>
    /// When it was issued.
    /// </summary>
    [JsonPropertyName("finalized_at")]
    public DateTimeOffset? FinalizedAt { get; init; }

    /// <summary>
    /// The credit note's id.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    /// The invoice it credits: <c>GET /api/v2/invoices/{id}</c>.
    /// </summary>
    [JsonPropertyName("invoice")]
    public required InvoiceRef Invoice { get; init; }

    /// <summary>
    /// Its lines, as issued; read on a single note, absent from lists.
    /// </summary>
    [JsonPropertyName("lines")]
    public IReadOnlyList<DocumentLine>? Lines { get; init; }

    /// <summary>
    /// A note printed on it.
    /// </summary>
    [JsonPropertyName("memo")]
    public string? Memo { get; init; }

    /// <summary>
    /// Its number as printed.
    /// </summary>
    [JsonPropertyName("number")]
    public required string Number { get; init; }

    /// <summary>
    /// Who issued it, and why.
    /// </summary>
    [JsonPropertyName("origin")]
    public required CreditNoteOrigin Origin { get; init; }

    /// <summary>
    /// Why it was issued.
    /// </summary>
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    /// <summary>
    /// Where the money of a refund note stands; read on a single note, absent from lists and on
    /// other notes.
    /// </summary>
    [JsonPropertyName("refund_status")]
    public RefundStatus? RefundStatus { get; init; }

    /// <summary>
    /// Of the total, what is to be refunded in money (positive): <c>refund_status</c> says whether
    /// the money moved.
    /// </summary>
    [JsonPropertyName("refunded")]
    public required long Refunded { get; init; }

    /// <summary>
    /// Where it is.
    /// </summary>
    [JsonPropertyName("status")]
    public required CreditNoteStatus Status { get; init; }

    /// <summary>
    /// The subscription its invoice bills; absent for a one-off invoice's.
    /// </summary>
    [JsonPropertyName("subscription")]
    public SubscriptionRef? Subscription { get; init; }

    /// <summary>
    /// Before tax.
    /// </summary>
    [JsonPropertyName("subtotal")]
    public required long Subtotal { get; init; }

    /// <summary>
    /// The tax given back.
    /// </summary>
    [JsonPropertyName("tax")]
    public required long Tax { get; init; }

    /// <summary>
    /// Its tax, one entry per rate.
    /// </summary>
    [JsonPropertyName("taxes")]
    public required IReadOnlyList<DocumentTax> Taxes { get; init; }

    /// <summary>
    /// <c>subtotal + tax</c>.
    /// </summary>
    [JsonPropertyName("total")]
    public required long Total { get; init; }

    /// <summary>
    /// How the credited amount goes back to the customer.
    /// </summary>
    [JsonPropertyName("type")]
    public required CreditNoteType Type { get; init; }

    /// <summary>
    /// When it last changed.
    /// </summary>
    [JsonPropertyName("updated_at")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// When it was voided.
    /// </summary>
    [JsonPropertyName("voided_at")]
    public DateTimeOffset? VoidedAt { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CreditNote? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(CreatedAt, other.CreatedAt)
        && global::Meteroid.Equality.Equal(Credited, other.Credited)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(CustomProperties, other.CustomProperties)
        && global::Meteroid.Equality.Equal(Customer, other.Customer)
        && global::Meteroid.Equality.Equal(CustomerDetails, other.CustomerDetails)
        && global::Meteroid.Equality.Equal(DebtCancelled, other.DebtCancelled)
        && global::Meteroid.Equality.Equal(EinvoicingStatus, other.EinvoicingStatus)
        && global::Meteroid.Equality.Equal(Files, other.Files)
        && global::Meteroid.Equality.Equal(FinalizedAt, other.FinalizedAt)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(Invoice, other.Invoice)
        && global::Meteroid.Equality.Equal(Lines, other.Lines)
        && global::Meteroid.Equality.Equal(Memo, other.Memo)
        && global::Meteroid.Equality.Equal(Number, other.Number)
        && global::Meteroid.Equality.Equal(Origin, other.Origin)
        && global::Meteroid.Equality.Equal(Reason, other.Reason)
        && global::Meteroid.Equality.Equal(RefundStatus, other.RefundStatus)
        && global::Meteroid.Equality.Equal(Refunded, other.Refunded)
        && global::Meteroid.Equality.Equal(Status, other.Status)
        && global::Meteroid.Equality.Equal(Subscription, other.Subscription)
        && global::Meteroid.Equality.Equal(Subtotal, other.Subtotal)
        && global::Meteroid.Equality.Equal(Tax, other.Tax)
        && global::Meteroid.Equality.Equal(Taxes, other.Taxes)
        && global::Meteroid.Equality.Equal(Total, other.Total)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(UpdatedAt, other.UpdatedAt)
        && global::Meteroid.Equality.Equal(VoidedAt, other.VoidedAt)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(CreatedAt));
        hash.Add(global::Meteroid.Equality.Hash(Credited));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(CustomProperties));
        hash.Add(global::Meteroid.Equality.Hash(Customer));
        hash.Add(global::Meteroid.Equality.Hash(CustomerDetails));
        hash.Add(global::Meteroid.Equality.Hash(DebtCancelled));
        hash.Add(global::Meteroid.Equality.Hash(EinvoicingStatus));
        hash.Add(global::Meteroid.Equality.Hash(Files));
        hash.Add(global::Meteroid.Equality.Hash(FinalizedAt));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(Invoice));
        hash.Add(global::Meteroid.Equality.Hash(Lines));
        hash.Add(global::Meteroid.Equality.Hash(Memo));
        hash.Add(global::Meteroid.Equality.Hash(Number));
        hash.Add(global::Meteroid.Equality.Hash(Origin));
        hash.Add(global::Meteroid.Equality.Hash(Reason));
        hash.Add(global::Meteroid.Equality.Hash(RefundStatus));
        hash.Add(global::Meteroid.Equality.Hash(Refunded));
        hash.Add(global::Meteroid.Equality.Hash(Status));
        hash.Add(global::Meteroid.Equality.Hash(Subscription));
        hash.Add(global::Meteroid.Equality.Hash(Subtotal));
        hash.Add(global::Meteroid.Equality.Hash(Tax));
        hash.Add(global::Meteroid.Equality.Hash(Taxes));
        hash.Add(global::Meteroid.Equality.Hash(Total));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(UpdatedAt));
        hash.Add(global::Meteroid.Equality.Hash(VoidedAt));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

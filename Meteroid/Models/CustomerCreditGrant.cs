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
/// A lot of credit given to or bought by the customer.
/// </summary>
public sealed partial record CustomerCreditGrant
{
    /// <summary>
    /// Credit granted, in minor units of <c>currency</c> or <c>credit_unit</c>.
    /// </summary>
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    /// <summary>
    /// What the credit pays, combined with <c>products</c>.
    /// </summary>
    [JsonPropertyName("applies_to")]
    public required AppliesTo AppliesTo { get; init; }

    /// <summary>
    /// On the response that created paid credit costing less than its amount: the promotional
    /// grant made beside it for the difference.
    /// </summary>
    [JsonPropertyName("bonus_grant")]
    public string? BonusGrant { get; init; }

    /// <summary>
    /// What the whole grant was paid, net of tax.
    /// </summary>
    [JsonPropertyName("cost")]
    public Money? Cost { get; init; }

    /// <summary>
    /// <c>cost</c> per one credit, in major units of its currency (<c>"0.008"</c>).
    /// </summary>
    [JsonPropertyName("cost_basis")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public decimal? CostBasis { get; init; }

    /// <summary>
    /// When the grant was recorded.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The credit note that gave the credit back.
    /// </summary>
    [JsonPropertyName("credit_note")]
    public CreditNoteRef? CreditNote { get; init; }

    /// <summary>
    /// The credit unit its amounts are in; absent for a currency.
    /// </summary>
    [JsonPropertyName("credit_unit")]
    public CreditUnitRef? CreditUnit { get; init; }

    /// <summary>
    /// Decimal places of <c>credit_unit</c>: amounts are integers of 10^-precision credit.
    /// </summary>
    [JsonPropertyName("credit_unit_precision")]
    public int? CreditUnitPrecision { get; init; }

    /// <summary>
    /// The currency of its amounts (ISO 4217); absent for a credit unit grant.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    /// <summary>
    /// When the credit became, or becomes, spendable.
    /// </summary>
    [JsonPropertyName("effective_at")]
    public required DateTimeOffset EffectiveAt { get; init; }

    /// <summary>
    /// When the subscription it belongs to ended: unspent credit lapses then, even before
    /// <c>expires_at</c>.
    /// </summary>
    [JsonPropertyName("ended_at")]
    public DateTimeOffset? EndedAt { get; init; }

    /// <summary>
    /// Lost to expiry; present only on an expired grant.
    /// </summary>
    [JsonPropertyName("expired_amount")]
    public long? ExpiredAmount { get; init; }

    /// <summary>
    /// When unspent credit lapses; absent when it never does.
    /// </summary>
    [JsonPropertyName("expires_at")]
    public DateTimeOffset? ExpiresAt { get; init; }

    /// <summary>
    /// The grant's id.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    /// The invoice that sold the credit, or whose void or negative total gave it back.
    /// </summary>
    [JsonPropertyName("invoice")]
    public InvoiceRef? Invoice { get; init; }

    /// <summary>
    /// The group the grant is shown in.
    /// </summary>
    [JsonPropertyName("kind")]
    public required GrantKind Kind { get; init; }

    /// <summary>
    /// The group's name as shown: "Included with Pro", "Purchased credit"…
    /// </summary>
    [JsonPropertyName("kind_label")]
    public required string KindLabel { get; init; }

    /// <summary>
    /// Lower is drawn first among grants paying the same charges.
    /// </summary>
    [JsonPropertyName("priority")]
    public required int Priority { get; init; }

    /// <summary>
    /// The products whose charges it pays; empty for every product.
    /// </summary>
    [JsonPropertyName("products")]
    public required IReadOnlyList<ProductRef> Products { get; init; }

    /// <summary>
    /// Shown on the credit ledger.
    /// </summary>
    [JsonPropertyName("reason")]
    public required string Reason { get; init; }

    /// <summary>
    /// Your own reference, e.g. a contract or support ticket.
    /// </summary>
    [JsonPropertyName("reference")]
    public string? Reference { get; init; }

    /// <summary>
    /// Not spent yet, in the same minor units.
    /// </summary>
    [JsonPropertyName("remaining")]
    public required long Remaining { get; init; }

    /// <summary>
    /// Where the credit came from.
    /// </summary>
    [JsonPropertyName("source")]
    public required GrantSource Source { get; init; }

    /// <summary>
    /// Where the grant is.
    /// </summary>
    [JsonPropertyName("status")]
    public required GrantStatus Status { get; init; }

    /// <summary>
    /// The subscription it belongs to: it pays that subscription's charges only.
    /// </summary>
    [JsonPropertyName("subscription")]
    public SubscriptionRef? Subscription { get; init; }

    /// <summary>
    /// Whether it applies after tax (<c>paid</c>) or before (<c>promotional</c>).
    /// </summary>
    [JsonPropertyName("type")]
    public required GrantType Type { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CustomerCreditGrant? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Amount, other.Amount)
        && global::Meteroid.Equality.Equal(AppliesTo, other.AppliesTo)
        && global::Meteroid.Equality.Equal(BonusGrant, other.BonusGrant)
        && global::Meteroid.Equality.Equal(Cost, other.Cost)
        && global::Meteroid.Equality.Equal(CostBasis, other.CostBasis)
        && global::Meteroid.Equality.Equal(CreatedAt, other.CreatedAt)
        && global::Meteroid.Equality.Equal(CreditNote, other.CreditNote)
        && global::Meteroid.Equality.Equal(CreditUnit, other.CreditUnit)
        && global::Meteroid.Equality.Equal(CreditUnitPrecision, other.CreditUnitPrecision)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(EffectiveAt, other.EffectiveAt)
        && global::Meteroid.Equality.Equal(EndedAt, other.EndedAt)
        && global::Meteroid.Equality.Equal(ExpiredAmount, other.ExpiredAmount)
        && global::Meteroid.Equality.Equal(ExpiresAt, other.ExpiresAt)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(Invoice, other.Invoice)
        && global::Meteroid.Equality.Equal(Kind, other.Kind)
        && global::Meteroid.Equality.Equal(KindLabel, other.KindLabel)
        && global::Meteroid.Equality.Equal(Priority, other.Priority)
        && global::Meteroid.Equality.Equal(Products, other.Products)
        && global::Meteroid.Equality.Equal(Reason, other.Reason)
        && global::Meteroid.Equality.Equal(Reference, other.Reference)
        && global::Meteroid.Equality.Equal(Remaining, other.Remaining)
        && global::Meteroid.Equality.Equal(Source, other.Source)
        && global::Meteroid.Equality.Equal(Status, other.Status)
        && global::Meteroid.Equality.Equal(Subscription, other.Subscription)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Amount));
        hash.Add(global::Meteroid.Equality.Hash(AppliesTo));
        hash.Add(global::Meteroid.Equality.Hash(BonusGrant));
        hash.Add(global::Meteroid.Equality.Hash(Cost));
        hash.Add(global::Meteroid.Equality.Hash(CostBasis));
        hash.Add(global::Meteroid.Equality.Hash(CreatedAt));
        hash.Add(global::Meteroid.Equality.Hash(CreditNote));
        hash.Add(global::Meteroid.Equality.Hash(CreditUnit));
        hash.Add(global::Meteroid.Equality.Hash(CreditUnitPrecision));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(EffectiveAt));
        hash.Add(global::Meteroid.Equality.Hash(EndedAt));
        hash.Add(global::Meteroid.Equality.Hash(ExpiredAmount));
        hash.Add(global::Meteroid.Equality.Hash(ExpiresAt));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(Invoice));
        hash.Add(global::Meteroid.Equality.Hash(Kind));
        hash.Add(global::Meteroid.Equality.Hash(KindLabel));
        hash.Add(global::Meteroid.Equality.Hash(Priority));
        hash.Add(global::Meteroid.Equality.Hash(Products));
        hash.Add(global::Meteroid.Equality.Hash(Reason));
        hash.Add(global::Meteroid.Equality.Hash(Reference));
        hash.Add(global::Meteroid.Equality.Hash(Remaining));
        hash.Add(global::Meteroid.Equality.Hash(Source));
        hash.Add(global::Meteroid.Equality.Hash(Status));
        hash.Add(global::Meteroid.Equality.Hash(Subscription));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

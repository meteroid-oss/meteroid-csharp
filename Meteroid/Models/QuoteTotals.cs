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
/// What the quote adds up to, amounts in minor units of <c>currency</c>.
/// </summary>
public sealed partial record QuoteTotals
{
    /// <summary>The <c>contract</c> property.</summary>
    [JsonPropertyName("contract")]
    public ContractValue? Contract { get; init; }

    /// <summary>The <c>currency</c> property.</summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    /// <summary>
    /// The subscription's first invoice, before tax.
    /// </summary>
    [JsonPropertyName("first_invoice")]
    public long? FirstInvoice { get; init; }

    /// <summary>
    /// The day it is issued.
    /// </summary>
    [JsonPropertyName("first_invoice_date")]
    public DateOnly? FirstInvoiceDate { get; init; }

    /// <summary>
    /// By cadence, shortest first; one-time charges last.
    /// </summary>
    [JsonPropertyName("recurring")]
    public required IReadOnlyList<QuoteRecurringTotal> Recurring { get; init; }

    /// <summary>
    /// Some line bills usage, which the totals leave out.
    /// </summary>
    [JsonPropertyName("usage")]
    public required bool Usage { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(QuoteTotals? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Contract, other.Contract)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(FirstInvoice, other.FirstInvoice)
        && global::Meteroid.Equality.Equal(FirstInvoiceDate, other.FirstInvoiceDate)
        && global::Meteroid.Equality.Equal(Recurring, other.Recurring)
        && global::Meteroid.Equality.Equal(Usage, other.Usage)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Contract));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(FirstInvoice));
        hash.Add(global::Meteroid.Equality.Hash(FirstInvoiceDate));
        hash.Add(global::Meteroid.Equality.Hash(Recurring));
        hash.Add(global::Meteroid.Equality.Hash(Usage));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

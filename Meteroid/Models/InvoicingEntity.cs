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
/// A legal entity the tenant invoices from: the seller its invoices and credit notes print, with
/// its own numbering, currency of account and payment providers.
/// </summary>
public sealed partial record InvoicingEntity
{
    /// <summary>
    /// ISO 4217: the currency its books are kept in.
    /// </summary>
    [JsonPropertyName("accounting_currency")]
    public required string AccountingCurrency { get; init; }

    /// <summary>
    /// Its address, as its documents print it.
    /// </summary>
    [JsonPropertyName("address")]
    public required Address Address { get; init; }

    /// <summary>
    /// ISO 3166-1 alpha-2: where it is established, which its tax follows.
    /// </summary>
    [JsonPropertyName("country")]
    public required string Country { get; init; }

    /// <summary>
    /// The tenant's default: the one a customer created without <c>invoicing.entity</c> is invoiced
    /// from. One entity of a tenant exactly.
    /// </summary>
    [JsonPropertyName("default")]
    public required bool Default { get; init; }

    /// <summary>
    /// Its id, <c>ive_…</c>: what a customer's <c>invoicing.entity</c> names.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    /// The seller's legal name, as its documents print it.
    /// </summary>
    [JsonPropertyName("legal_name")]
    public required string LegalName { get; init; }

    /// <summary>
    /// Its national register identifier (SIREN/SIRET, HRB…).
    /// </summary>
    [JsonPropertyName("legal_number")]
    public string? LegalNumber { get; init; }

    /// <summary>
    /// Days an invoice is due after it is issued, unless its customer or subscription says
    /// otherwise.
    /// </summary>
    [JsonPropertyName("net_terms")]
    public required int NetTerms { get; init; }

    /// <summary>
    /// Its VAT or tax registration number.
    /// </summary>
    [JsonPropertyName("vat_number")]
    public string? VatNumber { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(InvoicingEntity? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AccountingCurrency, other.AccountingCurrency)
        && global::Meteroid.Equality.Equal(Address, other.Address)
        && global::Meteroid.Equality.Equal(Country, other.Country)
        && global::Meteroid.Equality.Equal(Default, other.Default)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(LegalName, other.LegalName)
        && global::Meteroid.Equality.Equal(LegalNumber, other.LegalNumber)
        && global::Meteroid.Equality.Equal(NetTerms, other.NetTerms)
        && global::Meteroid.Equality.Equal(VatNumber, other.VatNumber)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AccountingCurrency));
        hash.Add(global::Meteroid.Equality.Hash(Address));
        hash.Add(global::Meteroid.Equality.Hash(Country));
        hash.Add(global::Meteroid.Equality.Hash(Default));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(LegalName));
        hash.Add(global::Meteroid.Equality.Hash(LegalNumber));
        hash.Add(global::Meteroid.Equality.Hash(NetTerms));
        hash.Add(global::Meteroid.Equality.Hash(VatNumber));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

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
/// How the customer is taxed, and the identifiers its invoices carry.
/// </summary>
public sealed partial record CustomerTax
{
    /// <summary>
    /// Tax rates applied to the customer's invoices in place of the computed ones; empty when
    /// the computed ones apply.
    /// </summary>
    [JsonPropertyName("custom_rates")]
    public required IReadOnlyList<CustomTaxRate> CustomRates { get; init; }

    /// <summary>
    /// The legal mention printed on an exempt customer's invoices.
    /// </summary>
    [JsonPropertyName("exemption_reason")]
    public string? ExemptionReason { get; init; }

    /// <summary>
    /// The national register identifier (SIREN/SIRET, HRB…), BT-47 of an e-invoice.
    /// </summary>
    [JsonPropertyName("legal_number")]
    public string? LegalNumber { get; init; }

    /// <summary>
    /// How the customer's invoices are taxed.
    /// </summary>
    [JsonPropertyName("status")]
    public required TaxStatus Status { get; init; }

    /// <summary>
    /// The customer's VAT or tax identification number, printed on its invoices.
    /// </summary>
    [JsonPropertyName("vat_number")]
    public string? VatNumber { get; init; }

    /// <summary>
    /// The VIES check of <c>vat_number</c>; absent when there is none to check.
    /// </summary>
    [JsonPropertyName("vat_number_status")]
    public VatNumberStatus? VatNumberStatus { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CustomerTax? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(CustomRates, other.CustomRates)
        && global::Meteroid.Equality.Equal(ExemptionReason, other.ExemptionReason)
        && global::Meteroid.Equality.Equal(LegalNumber, other.LegalNumber)
        && global::Meteroid.Equality.Equal(Status, other.Status)
        && global::Meteroid.Equality.Equal(VatNumber, other.VatNumber)
        && global::Meteroid.Equality.Equal(VatNumberStatus, other.VatNumberStatus)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(CustomRates));
        hash.Add(global::Meteroid.Equality.Hash(ExemptionReason));
        hash.Add(global::Meteroid.Equality.Hash(LegalNumber));
        hash.Add(global::Meteroid.Equality.Hash(Status));
        hash.Add(global::Meteroid.Equality.Hash(VatNumber));
        hash.Add(global::Meteroid.Equality.Hash(VatNumberStatus));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

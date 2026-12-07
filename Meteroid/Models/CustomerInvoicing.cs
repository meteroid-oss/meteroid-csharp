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
/// How the customer's invoices are issued and sent.
/// </summary>
public sealed partial record CustomerInvoicing
{
    /// <summary>
    /// The reference the customer routes invoices by (a Leitweg-ID), BT-10 of an e-invoice.
    /// </summary>
    [JsonPropertyName("buyer_reference")]
    public string? BuyerReference { get; init; }

    /// <summary>
    /// Where the customer receives e-invoices, BT-49 of an e-invoice.
    /// </summary>
    [JsonPropertyName("electronic_address")]
    public ElectronicAddress? ElectronicAddress { get; init; }

    /// <summary>
    /// Where invoices are sent, beside <c>email</c>.
    /// </summary>
    [JsonPropertyName("emails")]
    public required IReadOnlyList<string> Emails { get; init; }

    /// <summary>
    /// The invoicing entity issuing them (<c>GET /api/v2/invoicing-entities/{id}</c>).
    /// </summary>
    [JsonPropertyName("entity")]
    public required string Entity { get; init; }

    /// <summary>
    /// Document languages, most preferred first (BCP 47); empty follows the invoicing entity.
    /// </summary>
    [JsonPropertyName("preferred_locales")]
    public required IReadOnlyList<string> PreferredLocales { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CustomerInvoicing? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(BuyerReference, other.BuyerReference)
        && global::Meteroid.Equality.Equal(ElectronicAddress, other.ElectronicAddress)
        && global::Meteroid.Equality.Equal(Emails, other.Emails)
        && global::Meteroid.Equality.Equal(Entity, other.Entity)
        && global::Meteroid.Equality.Equal(PreferredLocales, other.PreferredLocales)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(BuyerReference));
        hash.Add(global::Meteroid.Equality.Hash(ElectronicAddress));
        hash.Add(global::Meteroid.Equality.Hash(Emails));
        hash.Add(global::Meteroid.Equality.Hash(Entity));
        hash.Add(global::Meteroid.Equality.Hash(PreferredLocales));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

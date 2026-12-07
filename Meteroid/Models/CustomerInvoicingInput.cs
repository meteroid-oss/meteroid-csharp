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
/// How the customer's invoices are issued and sent, as written; every field may be left out.
/// </summary>
public sealed partial record CustomerInvoicingInput
{
    /// <summary>
    /// The reference the customer routes invoices by (a Leitweg-ID), BT-10 of an e-invoice.
    /// </summary>
    [JsonPropertyName("buyer_reference")]
    public string? BuyerReference { get; init; }

    /// <summary>
    /// Where the customer receives e-invoices (BT-49).
    /// </summary>
    [JsonPropertyName("electronic_address")]
    public ElectronicAddress? ElectronicAddress { get; init; }

    /// <summary>
    /// Where invoices are sent, beside <c>email</c>; blank ones are dropped.
    /// </summary>
    [JsonPropertyName("emails")]
    public IReadOnlyList<string>? Emails { get; init; }

    /// <summary>
    /// The invoicing entity, by id (<c>GET /api/v2/invoicing-entities</c>); the tenant's default when
    /// left out.
    /// </summary>
    [JsonPropertyName("entity")]
    public string? Entity { get; init; }

    /// <summary>
    /// BCP 47 tags, most preferred first; one at least must be a language invoices are rendered
    /// in.
    /// </summary>
    [JsonPropertyName("preferred_locales")]
    public IReadOnlyList<string>? PreferredLocales { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CustomerInvoicingInput? other) =>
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

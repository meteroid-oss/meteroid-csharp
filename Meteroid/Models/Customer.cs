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
/// A customer: who is billed, in one currency, with its addresses, tax and invoicing settings.
/// </summary>
public sealed partial record Customer
{
    /// <summary>
    /// Where the customer came from; absent when nothing was recorded.
    /// </summary>
    [JsonPropertyName("acquisition")]
    public Acquisition? Acquisition { get; init; }

    /// <summary>
    /// Archived: kept, with what is linked to it, but left out of lists unless asked.
    /// </summary>
    [JsonPropertyName("archived")]
    public required bool Archived { get; init; }

    /// <summary>
    /// When it was archived; absent on a live customer.
    /// </summary>
    [JsonPropertyName("archived_at")]
    public DateTimeOffset? ArchivedAt { get; init; }

    /// <summary>
    /// The address printed on its invoices, which its tax is computed from.
    /// </summary>
    [JsonPropertyName("billing_address")]
    public Address? BillingAddress { get; init; }

    /// <summary>
    /// When it was created.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// What the customer is billed in (ISO 4217); absent until its first subscription, invoice
    /// or wallet credit sets it.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    /// <summary>
    /// Values of the tenant's customer properties, by key.
    /// </summary>
    [JsonPropertyName("custom_properties")]
    public required IReadOnlyDictionary<string, JsonNode> CustomProperties { get; init; }

    /// <summary>
    /// The billing email.
    /// </summary>
    [JsonPropertyName("email")]
    public string? Email { get; init; }

    /// <summary>
    /// The integrator's own id, unique per tenant; paths take it as the id does.
    /// </summary>
    [JsonPropertyName("external_id")]
    public string? ExternalId { get; init; }

    /// <summary>
    /// The person's given name; with <c>last_name</c>, an individual's name.
    /// </summary>
    [JsonPropertyName("first_name")]
    public string? FirstName { get; init; }

    /// <summary>
    /// The customer's id; paths take it, or the external id.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    /// How the customer's invoices are issued and sent.
    /// </summary>
    [JsonPropertyName("invoicing")]
    public required CustomerInvoicing Invoicing { get; init; }

    /// <summary>
    /// The person's family name; with <c>first_name</c>, an individual's name.
    /// </summary>
    [JsonPropertyName("last_name")]
    public string? LastName { get; init; }

    /// <summary>
    /// A company's name, or a person's full name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// The customer's phone number, as written.
    /// </summary>
    [JsonPropertyName("phone")]
    public string? Phone { get; init; }

    /// <summary>
    /// Where goods are shipped.
    /// </summary>
    [JsonPropertyName("shipping_address")]
    public ShippingAddress? ShippingAddress { get; init; }

    /// <summary>
    /// How the customer is taxed, and the identifiers its invoices carry.
    /// </summary>
    [JsonPropertyName("tax")]
    public required CustomerTax Tax { get; init; }

    /// <summary>
    /// A company or a person.
    /// </summary>
    [JsonPropertyName("type")]
    public required CustomerKind Type { get; init; }

    /// <summary>
    /// When it last changed.
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(Customer? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Acquisition, other.Acquisition)
        && global::Meteroid.Equality.Equal(Archived, other.Archived)
        && global::Meteroid.Equality.Equal(ArchivedAt, other.ArchivedAt)
        && global::Meteroid.Equality.Equal(BillingAddress, other.BillingAddress)
        && global::Meteroid.Equality.Equal(CreatedAt, other.CreatedAt)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(CustomProperties, other.CustomProperties)
        && global::Meteroid.Equality.Equal(Email, other.Email)
        && global::Meteroid.Equality.Equal(ExternalId, other.ExternalId)
        && global::Meteroid.Equality.Equal(FirstName, other.FirstName)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(Invoicing, other.Invoicing)
        && global::Meteroid.Equality.Equal(LastName, other.LastName)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(Phone, other.Phone)
        && global::Meteroid.Equality.Equal(ShippingAddress, other.ShippingAddress)
        && global::Meteroid.Equality.Equal(Tax, other.Tax)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(UpdatedAt, other.UpdatedAt)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Acquisition));
        hash.Add(global::Meteroid.Equality.Hash(Archived));
        hash.Add(global::Meteroid.Equality.Hash(ArchivedAt));
        hash.Add(global::Meteroid.Equality.Hash(BillingAddress));
        hash.Add(global::Meteroid.Equality.Hash(CreatedAt));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(CustomProperties));
        hash.Add(global::Meteroid.Equality.Hash(Email));
        hash.Add(global::Meteroid.Equality.Hash(ExternalId));
        hash.Add(global::Meteroid.Equality.Hash(FirstName));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(Invoicing));
        hash.Add(global::Meteroid.Equality.Hash(LastName));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(Phone));
        hash.Add(global::Meteroid.Equality.Hash(ShippingAddress));
        hash.Add(global::Meteroid.Equality.Hash(Tax));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(UpdatedAt));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

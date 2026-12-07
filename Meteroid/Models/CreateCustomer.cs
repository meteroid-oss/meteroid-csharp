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
/// A customer as written: the body of <c>POST /customers</c>, and what a merge patch of
/// <c>PATCH /customers/{id_or_external_id}</c> applies to.
/// </summary>
public sealed partial record CreateCustomer
{
    /// <summary>
    /// Where the customer came from.
    /// </summary>
    [JsonPropertyName("acquisition")]
    public Acquisition? Acquisition { get; init; }

    /// <summary>
    /// The address printed on its invoices; an individual needs one with a <c>country</c>.
    /// </summary>
    [JsonPropertyName("billing_address")]
    public Address? BillingAddress { get; init; }

    /// <summary>
    /// One of the tenant's currencies (ISO 4217), read in upper case. Omitted: the customer's
    /// first subscription, invoice or wallet credit sets it.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    /// <summary>
    /// Values of the tenant's customer properties, by key, checked against their definitions
    /// (<c>GET /custom-property-definitions</c>).
    /// </summary>
    [JsonPropertyName("custom_properties")]
    public IReadOnlyDictionary<string, JsonNode>? CustomProperties { get; init; }

    /// <summary>
    /// The billing email.
    /// </summary>
    [JsonPropertyName("email")]
    public string? Email { get; init; }

    /// <summary>
    /// The integrator's own id, unique per tenant (<c>409 code_taken</c> when another customer has
    /// it), which paths then take. 1 to 255 bytes, never starting like a customer id (<c>cus_</c>).
    /// </summary>
    [JsonPropertyName("external_id")]
    public string? ExternalId { get; init; }

    /// <summary>
    /// The person's given name; required, with <c>last_name</c>, for an individual.
    /// </summary>
    [JsonPropertyName("first_name")]
    public string? FirstName { get; init; }

    /// <summary>
    /// How its invoices are issued and sent; the tenant's default invoicing entity when left
    /// out.
    /// </summary>
    [JsonPropertyName("invoicing")]
    public CustomerInvoicingInput? Invoicing { get; init; }

    /// <summary>
    /// The person's family name; required, with <c>first_name</c>, for an individual.
    /// </summary>
    [JsonPropertyName("last_name")]
    public string? LastName { get; init; }

    /// <summary>
    /// Required for a company, 1 to 255 characters; a person's is made of <c>first_name</c> and
    /// <c>last_name</c>.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The customer's phone number, kept as written.
    /// </summary>
    [JsonPropertyName("phone")]
    public string? Phone { get; init; }

    /// <summary>
    /// Where goods are shipped.
    /// </summary>
    [JsonPropertyName("shipping_address")]
    public ShippingAddress? ShippingAddress { get; init; }

    /// <summary>
    /// On creation only: subscribes the customer to a product family's sign-up plan, both
    /// written or neither. Needs the portal self-service feature, and a restricted key the
    /// subscriptions write permission as well.
    /// </summary>
    [JsonPropertyName("signup")]
    public SignupInput? Signup { get; init; }

    /// <summary>
    /// How the customer is taxed; taxable, with no identifier, when left out.
    /// </summary>
    [JsonPropertyName("tax")]
    public CustomerTaxInput? Tax { get; init; }

    /// <summary>
    /// A company or a person; <c>company</c> by default.
    /// </summary>
    [JsonPropertyName("type")]
    public CustomerKind? Type { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CreateCustomer? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Acquisition, other.Acquisition)
        && global::Meteroid.Equality.Equal(BillingAddress, other.BillingAddress)
        && global::Meteroid.Equality.Equal(Currency, other.Currency)
        && global::Meteroid.Equality.Equal(CustomProperties, other.CustomProperties)
        && global::Meteroid.Equality.Equal(Email, other.Email)
        && global::Meteroid.Equality.Equal(ExternalId, other.ExternalId)
        && global::Meteroid.Equality.Equal(FirstName, other.FirstName)
        && global::Meteroid.Equality.Equal(Invoicing, other.Invoicing)
        && global::Meteroid.Equality.Equal(LastName, other.LastName)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(Phone, other.Phone)
        && global::Meteroid.Equality.Equal(ShippingAddress, other.ShippingAddress)
        && global::Meteroid.Equality.Equal(Signup, other.Signup)
        && global::Meteroid.Equality.Equal(Tax, other.Tax)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Acquisition));
        hash.Add(global::Meteroid.Equality.Hash(BillingAddress));
        hash.Add(global::Meteroid.Equality.Hash(Currency));
        hash.Add(global::Meteroid.Equality.Hash(CustomProperties));
        hash.Add(global::Meteroid.Equality.Hash(Email));
        hash.Add(global::Meteroid.Equality.Hash(ExternalId));
        hash.Add(global::Meteroid.Equality.Hash(FirstName));
        hash.Add(global::Meteroid.Equality.Hash(Invoicing));
        hash.Add(global::Meteroid.Equality.Hash(LastName));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(Phone));
        hash.Add(global::Meteroid.Equality.Hash(ShippingAddress));
        hash.Add(global::Meteroid.Equality.Hash(Signup));
        hash.Add(global::Meteroid.Equality.Hash(Tax));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

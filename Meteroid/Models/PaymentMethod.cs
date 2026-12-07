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
/// An instrument the customer saved with a payment provider.
/// </summary>
public sealed partial record PaymentMethod
{
    /// <summary>
    /// The end of a bank account's number, for a debit or a transfer.
    /// </summary>
    [JsonPropertyName("account_number_hint")]
    public string? AccountNumberHint { get; init; }

    /// <summary>
    /// A card's details; absent on another type.
    /// </summary>
    [JsonPropertyName("card")]
    public PaymentCard? Card { get; init; }

    /// <summary>The <c>created_at</c> property.</summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The customer's default: what an invoice, a top-up or an automatic top-up is charged with
    /// when it names none. One payment method of a customer at most.
    /// </summary>
    [JsonPropertyName("default")]
    public required bool Default { get; init; }

    /// <summary>
    /// Its id: what a top-up's <c>payment_method</c> names.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    /// As the customer knows it: <c>Visa •••• 4242</c>, <c>SEPA Direct Debit •••• 1234</c>.
    /// </summary>
    [JsonPropertyName("label")]
    public required string Label { get; init; }

    /// <summary>The <c>type</c> property.</summary>
    [JsonPropertyName("type")]
    public required PaymentMethodType Type { get; init; }

    /// <summary>The <c>updated_at</c> property.</summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(PaymentMethod? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AccountNumberHint, other.AccountNumberHint)
        && global::Meteroid.Equality.Equal(Card, other.Card)
        && global::Meteroid.Equality.Equal(CreatedAt, other.CreatedAt)
        && global::Meteroid.Equality.Equal(Default, other.Default)
        && global::Meteroid.Equality.Equal(Id, other.Id)
        && global::Meteroid.Equality.Equal(Label, other.Label)
        && global::Meteroid.Equality.Equal(Type, other.Type)
        && global::Meteroid.Equality.Equal(UpdatedAt, other.UpdatedAt)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AccountNumberHint));
        hash.Add(global::Meteroid.Equality.Hash(Card));
        hash.Add(global::Meteroid.Equality.Hash(CreatedAt));
        hash.Add(global::Meteroid.Equality.Hash(Default));
        hash.Add(global::Meteroid.Equality.Hash(Id));
        hash.Add(global::Meteroid.Equality.Hash(Label));
        hash.Add(global::Meteroid.Equality.Hash(Type));
        hash.Add(global::Meteroid.Equality.Hash(UpdatedAt));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

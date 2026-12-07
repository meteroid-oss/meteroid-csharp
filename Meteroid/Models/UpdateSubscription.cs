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
/// A merge patch: a field left out is unchanged, <c>null</c> clears it.
/// </summary>
public sealed partial record UpdateSubscription
{
    /// <summary>
    /// Merged into the subscription's, validated against the tenant's custom property
    /// definitions.
    /// </summary>
    [JsonPropertyName("custom_properties")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<IReadOnlyDictionary<string, JsonNode>?>))]
    public MaybeUnset<IReadOnlyDictionary<string, JsonNode>?> CustomProperties { get; init; }

    /// <summary>
    /// The day it stops renewing and completes; <c>null</c>: it renews until cancelled. Only what is
    /// not billed yet moves: a date after today that cuts no period already billed (a date inside
    /// one is a cancellation on that date: <c>POST …/cancel</c>). Refused while a cancellation is
    /// scheduled, or a change on or after the date.
    /// </summary>
    [JsonPropertyName("end_date")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<DateOnly?>))]
    public MaybeUnset<DateOnly?> EndDate { get; init; }

    /// <summary>
    /// The subscription's own entitlement rows, written whole (<c>set</c> only): a row read back the
    /// same keeps its id and history, one changed gets a successor, one left out is revoked.
    /// <c>[]</c> revokes them all.
    /// </summary>
    [JsonPropertyName("entitlement_overrides")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<IReadOnlyList<EntitlementInput>?>))]
    public MaybeUnset<IReadOnlyList<EntitlementInput>?> EntitlementOverrides { get; init; }

    /// <summary>
    /// The integrator's own id, unique per tenant; <c>null</c> clears it.
    /// </summary>
    [JsonPropertyName("external_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<string?>))]
    public MaybeUnset<string?> ExternalId { get; init; }

    /// <summary>
    /// Its invoicing terms from now on, merged field by field.
    /// </summary>
    [JsonPropertyName("invoicing")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<InvoicingPatch?>))]
    public MaybeUnset<InvoicingPatch?> Invoicing { get; init; }

    /// <summary>
    /// How its invoices are paid from now on, replaced whole; <c>null</c>: as its invoicing entity
    /// offers.
    /// </summary>
    [JsonPropertyName("payment_methods")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<PaymentMethods?>))]
    public MaybeUnset<PaymentMethods?> PaymentMethods { get; init; }

    /// <summary>
    /// A stored resource of the customer to subscribe for, <c>{"id": …}</c> or
    /// <c>{"type": …, "key": …}</c>; <c>null</c>: the whole customer. Only before the subscription is active.
    /// </summary>
    [JsonPropertyName("resource")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<ResourceName?>))]
    public MaybeUnset<ResourceName?> Resource { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(UpdateSubscription? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(CustomProperties, other.CustomProperties)
        && global::Meteroid.Equality.Equal(EndDate, other.EndDate)
        && global::Meteroid.Equality.Equal(EntitlementOverrides, other.EntitlementOverrides)
        && global::Meteroid.Equality.Equal(ExternalId, other.ExternalId)
        && global::Meteroid.Equality.Equal(Invoicing, other.Invoicing)
        && global::Meteroid.Equality.Equal(PaymentMethods, other.PaymentMethods)
        && global::Meteroid.Equality.Equal(Resource, other.Resource)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(CustomProperties));
        hash.Add(global::Meteroid.Equality.Hash(EndDate));
        hash.Add(global::Meteroid.Equality.Hash(EntitlementOverrides));
        hash.Add(global::Meteroid.Equality.Hash(ExternalId));
        hash.Add(global::Meteroid.Equality.Hash(Invoicing));
        hash.Add(global::Meteroid.Equality.Hash(PaymentMethods));
        hash.Add(global::Meteroid.Equality.Hash(Resource));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

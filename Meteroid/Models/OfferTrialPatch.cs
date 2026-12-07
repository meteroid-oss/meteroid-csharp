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
/// A merge patch of an offer's trial: a field left out is unchanged, <c>null</c> clears
/// <c>entitlements_from</c>. <c>days</c> is required to give a trial to an offer without one.
/// </summary>
public sealed partial record OfferTrialPatch
{
    /// <summary>The <c>at_end</c> property.</summary>
    [JsonPropertyName("at_end")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<TrialAtEndInput?>))]
    public MaybeUnset<TrialAtEndInput?> AtEnd { get; init; }

    /// <summary>The <c>days</c> property.</summary>
    [JsonPropertyName("days")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<int?>))]
    public MaybeUnset<int?> Days { get; init; }

    /// <summary>The <c>entitlements_from</c> property.</summary>
    [JsonPropertyName("entitlements_from")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<string?>))]
    public MaybeUnset<string?> EntitlementsFrom { get; init; }

    /// <summary>The <c>missing_payment_method</c> property.</summary>
    [JsonPropertyName("missing_payment_method")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<TrialMissingPaymentMethodInput?>))]
    public MaybeUnset<TrialMissingPaymentMethodInput?> MissingPaymentMethod { get; init; }

    /// <summary>The <c>payment_method</c> property.</summary>
    [JsonPropertyName("payment_method")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<TrialPaymentMethod?>))]
    public MaybeUnset<TrialPaymentMethod?> PaymentMethod { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(OfferTrialPatch? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AtEnd, other.AtEnd)
        && global::Meteroid.Equality.Equal(Days, other.Days)
        && global::Meteroid.Equality.Equal(EntitlementsFrom, other.EntitlementsFrom)
        && global::Meteroid.Equality.Equal(MissingPaymentMethod, other.MissingPaymentMethod)
        && global::Meteroid.Equality.Equal(PaymentMethod, other.PaymentMethod)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AtEnd));
        hash.Add(global::Meteroid.Equality.Hash(Days));
        hash.Add(global::Meteroid.Equality.Hash(EntitlementsFrom));
        hash.Add(global::Meteroid.Equality.Hash(MissingPaymentMethod));
        hash.Add(global::Meteroid.Equality.Hash(PaymentMethod));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

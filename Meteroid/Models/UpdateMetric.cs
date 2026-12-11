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
/// A merge patch. The code, event code, aggregation, group, family and product never change.
/// </summary>
public sealed partial record UpdateMetric
{
    /// <summary>
    /// For a metric of money only; sent alone, the metric stays one of money.
    /// </summary>
    [JsonPropertyName("amounts_in")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<AmountsIn?>))]
    public MaybeUnset<AmountsIn?> AmountsIn { get; init; }

    /// <summary>
    /// Applies to the periods not yet finalized: their draft invoices are recomputed. Fixed
    /// once a subscription for a resource has invoiced the metric, refused while one is live.
    /// </summary>
    [JsonPropertyName("attributed_to")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<AttributedTo?>))]
    public MaybeUnset<AttributedTo?> AttributedTo { get; init; }

    /// <summary>
    /// The event property each invoice line is broken down by; <c>null</c> removes it. Refused
    /// (<c>403</c>) when usage breakdowns are not in the organization's plan.
    /// </summary>
    [JsonPropertyName("breakdown_by")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<string?>))]
    public MaybeUnset<string?> BreakdownBy { get; init; }

    /// <summary>The <c>description</c> property.</summary>
    [JsonPropertyName("description")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<string?>))]
    public MaybeUnset<string?> Description { get; init; }

    /// <summary>
    /// Replaces every filter; <c>[]</c> removes them.
    /// </summary>
    [JsonPropertyName("filters")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<IReadOnlyList<Filter>?>))]
    public MaybeUnset<IReadOnlyList<Filter>?> Filters { get; init; }

    /// <summary>
    /// Applies to the periods not yet finalized, as <c>unit_conversion</c> does.
    /// </summary>
    [JsonPropertyName("measures")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<MetricMeasure?>))]
    public MaybeUnset<MetricMeasure?> Measures { get; init; }

    /// <summary>The <c>name</c> property.</summary>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<string?>))]
    public MaybeUnset<string?> Name { get; init; }

    /// <summary>
    /// <c>null</c> removes it: usage is then priced as aggregated.
    /// </summary>
    [JsonPropertyName("unit_conversion")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<UnitConversion?>))]
    public MaybeUnset<UnitConversion?> UnitConversion { get; init; }

    /// <summary>
    /// Sent with <c>unit_singular</c>.
    /// </summary>
    [JsonPropertyName("unit_plural")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<string?>))]
    public MaybeUnset<string?> UnitPlural { get; init; }

    /// <summary>
    /// Sent with <c>unit_plural</c>; both <c>null</c> remove the unit.
    /// </summary>
    [JsonPropertyName("unit_singular")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonConverter(typeof(MaybeUnsetConverter<string?>))]
    public MaybeUnset<string?> UnitSingular { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(UpdateMetric? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AmountsIn, other.AmountsIn)
        && global::Meteroid.Equality.Equal(AttributedTo, other.AttributedTo)
        && global::Meteroid.Equality.Equal(BreakdownBy, other.BreakdownBy)
        && global::Meteroid.Equality.Equal(Description, other.Description)
        && global::Meteroid.Equality.Equal(Filters, other.Filters)
        && global::Meteroid.Equality.Equal(Measures, other.Measures)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(UnitConversion, other.UnitConversion)
        && global::Meteroid.Equality.Equal(UnitPlural, other.UnitPlural)
        && global::Meteroid.Equality.Equal(UnitSingular, other.UnitSingular)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AmountsIn));
        hash.Add(global::Meteroid.Equality.Hash(AttributedTo));
        hash.Add(global::Meteroid.Equality.Hash(BreakdownBy));
        hash.Add(global::Meteroid.Equality.Hash(Description));
        hash.Add(global::Meteroid.Equality.Hash(Filters));
        hash.Add(global::Meteroid.Equality.Hash(Measures));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(UnitConversion));
        hash.Add(global::Meteroid.Equality.Hash(UnitPlural));
        hash.Add(global::Meteroid.Equality.Hash(UnitSingular));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

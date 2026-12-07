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
/// An add-on to create: a priced charge, with what it grants.
/// </summary>
public sealed partial record CreateAddOn
{
    /// <summary>
    /// A priced charge (a quantity or a preset, and a price at least): one price per currency
    /// and cadence, each <c>*</c>. How it bills never changes once created.
    /// </summary>
    [JsonPropertyName("charge")]
    public required Charge Charge { get; init; }

    /// <summary>
    /// Unique per tenant, immutable; the name's slug when left out.
    /// </summary>
    [JsonPropertyName("code")]
    public string? Code { get; init; }

    /// <summary>
    /// 4,096 characters at most.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Its rows; <c>add</c> by default when it is bought several times or per seat, else <c>raise_to</c>.
    /// </summary>
    [JsonPropertyName("entitlements")]
    public IReadOnlyList<EntitlementInput>? Entitlements { get; init; }

    /// <summary>
    /// How many a subscription may hold, 1 or more; none: no limit. One charging per seat is
    /// held once.
    /// </summary>
    [JsonPropertyName("max_instances")]
    public int? MaxInstances { get; init; }

    /// <summary>
    /// 1 to 255 characters.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// Customers may add it themselves (portal, checkout); <c>false</c> when left out.
    /// </summary>
    [JsonPropertyName("self_serviceable")]
    public bool? SelfServiceable { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(CreateAddOn? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(Charge, other.Charge)
        && global::Meteroid.Equality.Equal(Code, other.Code)
        && global::Meteroid.Equality.Equal(Description, other.Description)
        && global::Meteroid.Equality.Equal(Entitlements, other.Entitlements)
        && global::Meteroid.Equality.Equal(MaxInstances, other.MaxInstances)
        && global::Meteroid.Equality.Equal(Name, other.Name)
        && global::Meteroid.Equality.Equal(SelfServiceable, other.SelfServiceable)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(Charge));
        hash.Add(global::Meteroid.Equality.Hash(Code));
        hash.Add(global::Meteroid.Equality.Hash(Description));
        hash.Add(global::Meteroid.Equality.Hash(Entitlements));
        hash.Add(global::Meteroid.Equality.Hash(MaxInstances));
        hash.Add(global::Meteroid.Equality.Hash(Name));
        hash.Add(global::Meteroid.Equality.Hash(SelfServiceable));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

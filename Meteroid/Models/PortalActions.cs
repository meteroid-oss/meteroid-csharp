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
/// What the customer may do with the subscription in the customer portal, by action; an action
/// left out is as the portal policy sets it.
/// </summary>
public sealed partial record PortalActions
{
    /// <summary>
    /// Adding seats.
    /// </summary>
    [JsonPropertyName("add_seats")]
    public PortalAccess? AddSeats { get; init; }

    /// <summary>
    /// Buying an add-on, or more of one.
    /// </summary>
    [JsonPropertyName("buy_add_ons")]
    public PortalAccess? BuyAddOns { get; init; }

    /// <summary>
    /// Cancelling the subscription.
    /// </summary>
    [JsonPropertyName("cancel")]
    public PortalAccess? Cancel { get; init; }

    /// <summary>
    /// Changing the level of a usage-levels charge; a lower level is a downgrade too.
    /// </summary>
    [JsonPropertyName("change_levels")]
    public PortalAccess? ChangeLevels { get; init; }

    /// <summary>
    /// Changing to a lower plan.
    /// </summary>
    [JsonPropertyName("downgrade")]
    public PortalAccess? Downgrade { get; init; }

    /// <summary>
    /// Removing an add-on, or some of it.
    /// </summary>
    [JsonPropertyName("remove_add_ons")]
    public PortalAccess? RemoveAddOns { get; init; }

    /// <summary>
    /// Removing seats.
    /// </summary>
    [JsonPropertyName("remove_seats")]
    public PortalAccess? RemoveSeats { get; init; }

    /// <summary>
    /// Changing to another option of its plan, e.g. monthly to annual.
    /// </summary>
    [JsonPropertyName("switch_option")]
    public PortalAccess? SwitchOption { get; init; }

    /// <summary>
    /// Changing to a higher plan.
    /// </summary>
    [JsonPropertyName("upgrade")]
    public PortalAccess? Upgrade { get; init; }

    /// <summary>The properties of the JSON object this SDK version does not know, sent back as they came.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Whether <paramref name="other"/> holds the same values, collections and JSON compared by content.</summary>
    /// <param name="other">The record to compare with.</param>
    /// <returns>Whether the records are equal.</returns>
    public bool Equals(PortalActions? other) =>
        other is not null
        && global::Meteroid.Equality.Equal(AddSeats, other.AddSeats)
        && global::Meteroid.Equality.Equal(BuyAddOns, other.BuyAddOns)
        && global::Meteroid.Equality.Equal(Cancel, other.Cancel)
        && global::Meteroid.Equality.Equal(ChangeLevels, other.ChangeLevels)
        && global::Meteroid.Equality.Equal(Downgrade, other.Downgrade)
        && global::Meteroid.Equality.Equal(RemoveAddOns, other.RemoveAddOns)
        && global::Meteroid.Equality.Equal(RemoveSeats, other.RemoveSeats)
        && global::Meteroid.Equality.Equal(SwitchOption, other.SwitchOption)
        && global::Meteroid.Equality.Equal(Upgrade, other.Upgrade)
        && global::Meteroid.Equality.Equal(AdditionalProperties, other.AdditionalProperties);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(global::Meteroid.Equality.Hash(AddSeats));
        hash.Add(global::Meteroid.Equality.Hash(BuyAddOns));
        hash.Add(global::Meteroid.Equality.Hash(Cancel));
        hash.Add(global::Meteroid.Equality.Hash(ChangeLevels));
        hash.Add(global::Meteroid.Equality.Hash(Downgrade));
        hash.Add(global::Meteroid.Equality.Hash(RemoveAddOns));
        hash.Add(global::Meteroid.Equality.Hash(RemoveSeats));
        hash.Add(global::Meteroid.Equality.Hash(SwitchOption));
        hash.Add(global::Meteroid.Equality.Hash(Upgrade));
        hash.Add(global::Meteroid.Equality.Hash(AdditionalProperties));
        return hash.ToHashCode();
    }
}

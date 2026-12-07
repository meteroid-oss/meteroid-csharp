// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// How a row combines with the value of the owners before it: the feature's defaults, then the
/// plan and its version, the subscription, its add-ons and the customer's overrides, in that
/// order.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<EntitlementEffect>))]
public readonly partial record struct EntitlementEffect(string Value) : IStringEnum<EntitlementEffect>
{
    /// <summary><c>set</c></summary>
    public static EntitlementEffect Set { get; } = new("set");

    /// <summary><c>add</c></summary>
    public static EntitlementEffect Add { get; } = new("add");

    /// <summary><c>raise_to</c></summary>
    public static EntitlementEffect RaiseTo { get; } = new("raise_to");

    /// <summary><c>cap_at</c></summary>
    public static EntitlementEffect CapAt { get; } = new("cap_at");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "set" or "add" or "raise_to" or "cap_at";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>set</c></summary>
        public const string Set = "set";

        /// <summary><c>add</c></summary>
        public const string Add = "add";

        /// <summary><c>raise_to</c></summary>
        public const string RaiseTo = "raise_to";

        /// <summary><c>cap_at</c></summary>
        public const string CapAt = "cap_at";
    }

    static EntitlementEffect IStringEnum<EntitlementEffect>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator EntitlementEffect(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

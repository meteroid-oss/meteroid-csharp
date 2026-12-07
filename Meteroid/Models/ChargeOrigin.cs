// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Where a charge of the subscription comes from: <c>plan</c> a charge of its plan, its price the
/// plan's or overridden for this subscription; <c>add_on</c> one of its add-ons; <c>amendment</c> added to
/// this subscription beside its plan, at its creation or by an amendment.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<ChargeOrigin>))]
public readonly partial record struct ChargeOrigin(string Value) : IStringEnum<ChargeOrigin>
{
    /// <summary><c>plan</c></summary>
    public static ChargeOrigin Plan { get; } = new("plan");

    /// <summary><c>add_on</c></summary>
    public static ChargeOrigin AddOn { get; } = new("add_on");

    /// <summary><c>amendment</c></summary>
    public static ChargeOrigin Amendment { get; } = new("amendment");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "plan" or "add_on" or "amendment";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>plan</c></summary>
        public const string Plan = "plan";

        /// <summary><c>add_on</c></summary>
        public const string AddOn = "add_on";

        /// <summary><c>amendment</c></summary>
        public const string Amendment = "amendment";
    }

    static ChargeOrigin IStringEnum<ChargeOrigin>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator ChargeOrigin(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

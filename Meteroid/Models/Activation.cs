// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What starts the subscription: <c>on_start</c> its start date; <c>on_checkout</c> the customer's
/// checkout; <c>manual</c> an operator, from the dashboard or <c>POST /subscriptions/{id}/activate</c>.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<Activation>))]
public readonly partial record struct Activation(string Value) : IStringEnum<Activation>
{
    /// <summary><c>on_start</c></summary>
    public static Activation OnStart { get; } = new("on_start");

    /// <summary><c>on_checkout</c></summary>
    public static Activation OnCheckout { get; } = new("on_checkout");

    /// <summary><c>manual</c></summary>
    public static Activation Manual { get; } = new("manual");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "on_start" or "on_checkout" or "manual";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>on_start</c></summary>
        public const string OnStart = "on_start";

        /// <summary><c>on_checkout</c></summary>
        public const string OnCheckout = "on_checkout";

        /// <summary><c>manual</c></summary>
        public const string Manual = "manual";
    }

    static Activation IStringEnum<Activation>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator Activation(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

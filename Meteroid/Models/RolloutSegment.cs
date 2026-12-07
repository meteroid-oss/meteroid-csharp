// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// <c>sales_led</c> for a subscription a person sold (its reasons say how), else <c>self_serve</c>.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<RolloutSegment>))]
public readonly partial record struct RolloutSegment(string Value) : IStringEnum<RolloutSegment>
{
    /// <summary><c>self_serve</c></summary>
    public static RolloutSegment SelfServe { get; } = new("self_serve");

    /// <summary><c>sales_led</c></summary>
    public static RolloutSegment SalesLed { get; } = new("sales_led");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "self_serve" or "sales_led";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>self_serve</c></summary>
        public const string SelfServe = "self_serve";

        /// <summary><c>sales_led</c></summary>
        public const string SalesLed = "sales_led";
    }

    static RolloutSegment IStringEnum<RolloutSegment>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator RolloutSegment(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

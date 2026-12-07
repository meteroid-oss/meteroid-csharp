// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// One of the known values below, or any other string a newer API version sends.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<RolloutSegmentReason>))]
public readonly partial record struct RolloutSegmentReason(string Value) : IStringEnum<RolloutSegmentReason>
{
    /// <summary><c>quote</c></summary>
    public static RolloutSegmentReason Quote { get; } = new("quote");

    /// <summary><c>operator</c></summary>
    public static RolloutSegmentReason Operator { get; } = new("operator");

    /// <summary><c>sales_led_plan</c></summary>
    public static RolloutSegmentReason SalesLedPlan { get; } = new("sales_led_plan");

    /// <summary><c>contract</c></summary>
    public static RolloutSegmentReason Contract { get; } = new("contract");

    /// <summary><c>negotiated</c></summary>
    public static RolloutSegmentReason Negotiated { get; } = new("negotiated");

    /// <summary><c>owner</c></summary>
    public static RolloutSegmentReason Owner { get; } = new("owner");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "quote" or "operator" or "sales_led_plan" or "contract" or "negotiated" or "owner";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>quote</c></summary>
        public const string Quote = "quote";

        /// <summary><c>operator</c></summary>
        public const string Operator = "operator";

        /// <summary><c>sales_led_plan</c></summary>
        public const string SalesLedPlan = "sales_led_plan";

        /// <summary><c>contract</c></summary>
        public const string Contract = "contract";

        /// <summary><c>negotiated</c></summary>
        public const string Negotiated = "negotiated";

        /// <summary><c>owner</c></summary>
        public const string Owner = "owner";
    }

    static RolloutSegmentReason IStringEnum<RolloutSegmentReason>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator RolloutSegmentReason(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

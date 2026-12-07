// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What kind of plan it is: <c>standard</c>, sold to anyone; <c>free</c>, subscribed without a payment
/// method; <c>custom</c>, negotiated for one customer.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<PlanType>))]
public readonly partial record struct PlanType(string Value) : IStringEnum<PlanType>
{
    /// <summary><c>standard</c></summary>
    public static PlanType Standard { get; } = new("standard");

    /// <summary><c>free</c></summary>
    public static PlanType Free { get; } = new("free");

    /// <summary><c>custom</c></summary>
    public static PlanType Custom { get; } = new("custom");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "standard" or "free" or "custom";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>standard</c></summary>
        public const string Standard = "standard";

        /// <summary><c>free</c></summary>
        public const string Free = "free";

        /// <summary><c>custom</c></summary>
        public const string Custom = "custom";
    }

    static PlanType IStringEnum<PlanType>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator PlanType(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

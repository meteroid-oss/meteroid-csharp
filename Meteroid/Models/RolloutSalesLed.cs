// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Who decides for a sales-led subscription: <c>owner_review</c> (its account owner) or <c>automatic</c>.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<RolloutSalesLed>))]
public readonly partial record struct RolloutSalesLed(string Value) : IStringEnum<RolloutSalesLed>
{
    /// <summary><c>owner_review</c></summary>
    public static RolloutSalesLed OwnerReview { get; } = new("owner_review");

    /// <summary><c>automatic</c></summary>
    public static RolloutSalesLed Automatic { get; } = new("automatic");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "owner_review" or "automatic";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>owner_review</c></summary>
        public const string OwnerReview = "owner_review";

        /// <summary><c>automatic</c></summary>
        public const string Automatic = "automatic";
    }

    static RolloutSalesLed IStringEnum<RolloutSalesLed>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator RolloutSalesLed(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

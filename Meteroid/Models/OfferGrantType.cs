// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What a grant gives.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<OfferGrantType>))]
public readonly partial record struct OfferGrantType(string Value) : IStringEnum<OfferGrantType>
{
    /// <summary><c>DISCOUNT</c></summary>
    public static OfferGrantType Discount { get; } = new("DISCOUNT");

    /// <summary><c>CREDIT</c></summary>
    public static OfferGrantType Credit { get; } = new("CREDIT");

    /// <summary><c>ENTITLEMENT</c></summary>
    public static OfferGrantType Entitlement { get; } = new("ENTITLEMENT");

    /// <summary><c>ADD_ON</c></summary>
    public static OfferGrantType AddOn { get; } = new("ADD_ON");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "DISCOUNT" or "CREDIT" or "ENTITLEMENT" or "ADD_ON";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>DISCOUNT</c></summary>
        public const string Discount = "DISCOUNT";

        /// <summary><c>CREDIT</c></summary>
        public const string Credit = "CREDIT";

        /// <summary><c>ENTITLEMENT</c></summary>
        public const string Entitlement = "ENTITLEMENT";

        /// <summary><c>ADD_ON</c></summary>
        public const string AddOn = "ADD_ON";
    }

    static OfferGrantType IStringEnum<OfferGrantType>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator OfferGrantType(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

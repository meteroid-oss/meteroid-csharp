// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// A signature given: <c>customer</c> by a recipient, <c>countersigner</c> by the seller.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<SignerRole>))]
public readonly partial record struct SignerRole(string Value) : IStringEnum<SignerRole>
{
    /// <summary><c>customer</c></summary>
    public static SignerRole Customer { get; } = new("customer");

    /// <summary><c>countersigner</c></summary>
    public static SignerRole Countersigner { get; } = new("countersigner");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "customer" or "countersigner";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>customer</c></summary>
        public const string Customer = "customer";

        /// <summary><c>countersigner</c></summary>
        public const string Countersigner = "countersigner";
    }

    static SignerRole IStringEnum<SignerRole>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator SignerRole(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Whose signing link it is.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<SigningRole>))]
public readonly partial record struct SigningRole(string Value) : IStringEnum<SigningRole>
{
    /// <summary><c>recipient</c></summary>
    public static SigningRole Recipient { get; } = new("recipient");

    /// <summary><c>countersigner</c></summary>
    public static SigningRole Countersigner { get; } = new("countersigner");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "recipient" or "countersigner";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>recipient</c></summary>
        public const string Recipient = "recipient";

        /// <summary><c>countersigner</c></summary>
        public const string Countersigner = "countersigner";
    }

    static SigningRole IStringEnum<SigningRole>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator SigningRole(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

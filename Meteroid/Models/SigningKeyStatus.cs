// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// A signing key's state: <c>active</c>, it signs new licenses; <c>retired</c>, rotated out and still
/// published in the JWKS so the licenses it signed keep verifying.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<SigningKeyStatus>))]
public readonly partial record struct SigningKeyStatus(string Value) : IStringEnum<SigningKeyStatus>
{
    /// <summary><c>active</c></summary>
    public static SigningKeyStatus Active { get; } = new("active");

    /// <summary><c>retired</c></summary>
    public static SigningKeyStatus Retired { get; } = new("retired");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "active" or "retired";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>active</c></summary>
        public const string Active = "active";

        /// <summary><c>retired</c></summary>
        public const string Retired = "retired";
    }

    static SigningKeyStatus IStringEnum<SigningKeyStatus>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator SigningKeyStatus(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

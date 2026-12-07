// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// <c>secret_key</c>: an API key.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<MeKeyKind>))]
public readonly partial record struct MeKeyKind(string Value) : IStringEnum<MeKeyKind>
{
    /// <summary><c>secret_key</c></summary>
    public static MeKeyKind SecretKey { get; } = new("secret_key");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "secret_key";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>secret_key</c></summary>
        public const string SecretKey = "secret_key";
    }

    static MeKeyKind IStringEnum<MeKeyKind>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator MeKeyKind(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

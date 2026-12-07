// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// How a signer proves who they are: <c>simple</c> by the link sent to them; <c>verified</c> also by a
/// code sent to their email or phone.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<SignatureLevel>))]
public readonly partial record struct SignatureLevel(string Value) : IStringEnum<SignatureLevel>
{
    /// <summary><c>simple</c></summary>
    public static SignatureLevel Simple { get; } = new("simple");

    /// <summary><c>verified</c></summary>
    public static SignatureLevel Verified { get; } = new("verified");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "simple" or "verified";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>simple</c></summary>
        public const string Simple = "simple";

        /// <summary><c>verified</c></summary>
        public const string Verified = "verified";
    }

    static SignatureLevel IStringEnum<SignatureLevel>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator SignatureLevel(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

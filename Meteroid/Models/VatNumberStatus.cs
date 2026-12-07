// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// The VIES check of the VAT number: <c>pending</c> (not checked yet), <c>valid</c>, <c>invalid</c>, or
/// <c>unavailable</c> (VIES could not answer).
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<VatNumberStatus>))]
public readonly partial record struct VatNumberStatus(string Value) : IStringEnum<VatNumberStatus>
{
    /// <summary><c>pending</c></summary>
    public static VatNumberStatus Pending { get; } = new("pending");

    /// <summary><c>valid</c></summary>
    public static VatNumberStatus Valid { get; } = new("valid");

    /// <summary><c>invalid</c></summary>
    public static VatNumberStatus Invalid { get; } = new("invalid");

    /// <summary><c>unavailable</c></summary>
    public static VatNumberStatus Unavailable { get; } = new("unavailable");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "pending" or "valid" or "invalid" or "unavailable";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>pending</c></summary>
        public const string Pending = "pending";

        /// <summary><c>valid</c></summary>
        public const string Valid = "valid";

        /// <summary><c>invalid</c></summary>
        public const string Invalid = "invalid";

        /// <summary><c>unavailable</c></summary>
        public const string Unavailable = "unavailable";
    }

    static VatNumberStatus IStringEnum<VatNumberStatus>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator VatNumberStatus(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

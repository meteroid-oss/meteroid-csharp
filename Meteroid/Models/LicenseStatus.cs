// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Where a license is: <c>pending</c>, issued and waiting for an installation to activate it with its
/// activation code; <c>active</c>, in force; <c>revoked</c>, no longer renewed.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<LicenseStatus>))]
public readonly partial record struct LicenseStatus(string Value) : IStringEnum<LicenseStatus>
{
    /// <summary><c>pending</c></summary>
    public static LicenseStatus Pending { get; } = new("pending");

    /// <summary><c>active</c></summary>
    public static LicenseStatus Active { get; } = new("active");

    /// <summary><c>revoked</c></summary>
    public static LicenseStatus Revoked { get; } = new("revoked");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "pending" or "active" or "revoked";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>pending</c></summary>
        public const string Pending = "pending";

        /// <summary><c>active</c></summary>
        public const string Active = "active";

        /// <summary><c>revoked</c></summary>
        public const string Revoked = "revoked";
    }

    static LicenseStatus IStringEnum<LicenseStatus>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator LicenseStatus(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

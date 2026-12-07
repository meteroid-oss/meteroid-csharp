// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Where a license stands on the process that answered.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<LicenseCondition>))]
public readonly partial record struct LicenseCondition(string Value) : IStringEnum<LicenseCondition>
{
    /// <summary><c>licensed</c></summary>
    public static LicenseCondition Licensed { get; } = new("licensed");

    /// <summary><c>unlicensed</c></summary>
    public static LicenseCondition Unlicensed { get; } = new("unlicensed");

    /// <summary><c>expired</c></summary>
    public static LicenseCondition Expired { get; } = new("expired");

    /// <summary><c>withdrawn</c></summary>
    public static LicenseCondition Withdrawn { get; } = new("withdrawn");

    /// <summary><c>rejected</c></summary>
    public static LicenseCondition Rejected { get; } = new("rejected");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "licensed" or "unlicensed" or "expired" or "withdrawn" or "rejected";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>licensed</c></summary>
        public const string Licensed = "licensed";

        /// <summary><c>unlicensed</c></summary>
        public const string Unlicensed = "unlicensed";

        /// <summary><c>expired</c></summary>
        public const string Expired = "expired";

        /// <summary><c>withdrawn</c></summary>
        public const string Withdrawn = "withdrawn";

        /// <summary><c>rejected</c></summary>
        public const string Rejected = "rejected";
    }

    static LicenseCondition IStringEnum<LicenseCondition>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator LicenseCondition(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

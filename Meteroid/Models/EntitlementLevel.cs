// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// <c>FEATURE</c> follows the feature's level, <c>CUSTOMER</c> is across all the customer's resources,
/// <c>TYPE</c> is per resource of <c>level_type_id</c>.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<EntitlementLevel>))]
public readonly partial record struct EntitlementLevel(string Value) : IStringEnum<EntitlementLevel>
{
    /// <summary><c>FEATURE</c></summary>
    public static EntitlementLevel Feature { get; } = new("FEATURE");

    /// <summary><c>CUSTOMER</c></summary>
    public static EntitlementLevel Customer { get; } = new("CUSTOMER");

    /// <summary><c>TYPE</c></summary>
    public static EntitlementLevel Type { get; } = new("TYPE");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "FEATURE" or "CUSTOMER" or "TYPE";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>FEATURE</c></summary>
        public const string Feature = "FEATURE";

        /// <summary><c>CUSTOMER</c></summary>
        public const string Customer = "CUSTOMER";

        /// <summary><c>TYPE</c></summary>
        public const string Type = "TYPE";
    }

    static EntitlementLevel IStringEnum<EntitlementLevel>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator EntitlementLevel(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

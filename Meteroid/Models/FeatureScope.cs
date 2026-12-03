// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// One of the known values below, or any other string a newer API version sends.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<FeatureScope>))]
public readonly partial record struct FeatureScope(string Value) : IStringEnum<FeatureScope>
{
    /// <summary><c>customer</c></summary>
    public static FeatureScope Customer { get; } = new("customer");

    /// <summary><c>resource</c></summary>
    public static FeatureScope Resource { get; } = new("resource");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "customer" or "resource";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>customer</c></summary>
        public const string Customer = "customer";

        /// <summary><c>resource</c></summary>
        public const string Resource = "resource";
    }

    static FeatureScope IStringEnum<FeatureScope>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator FeatureScope(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

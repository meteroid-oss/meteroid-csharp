// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// One of the known values below, or any other string a newer API version sends.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<FeatureKind>))]
public readonly partial record struct FeatureKind(string Value) : IStringEnum<FeatureKind>
{
    /// <summary><c>BOOLEAN</c></summary>
    public static FeatureKind Boolean { get; } = new("BOOLEAN");

    /// <summary><c>VALUE</c></summary>
    public static FeatureKind ValueVariant { get; } = new("VALUE");

    /// <summary><c>LIMIT</c></summary>
    public static FeatureKind Limit { get; } = new("LIMIT");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "BOOLEAN" or "VALUE" or "LIMIT";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>BOOLEAN</c></summary>
        public const string Boolean = "BOOLEAN";

        /// <summary><c>VALUE</c></summary>
        public const string ValueVariant = "VALUE";

        /// <summary><c>LIMIT</c></summary>
        public const string Limit = "LIMIT";
    }

    static FeatureKind IStringEnum<FeatureKind>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator FeatureKind(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

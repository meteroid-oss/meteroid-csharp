// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What a feature grants: <c>boolean</c> on or off, a <c>value</c>, or a <c>limit</c> on usage.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<FeatureKind>))]
public readonly partial record struct FeatureKind(string Value) : IStringEnum<FeatureKind>
{
    /// <summary><c>boolean</c></summary>
    public static FeatureKind Boolean { get; } = new("boolean");

    /// <summary><c>value</c></summary>
    public static FeatureKind ValueVariant { get; } = new("value");

    /// <summary><c>limit</c></summary>
    public static FeatureKind Limit { get; } = new("limit");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "boolean" or "value" or "limit";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>boolean</c></summary>
        public const string Boolean = "boolean";

        /// <summary><c>value</c></summary>
        public const string ValueVariant = "value";

        /// <summary><c>limit</c></summary>
        public const string Limit = "limit";
    }

    static FeatureKind IStringEnum<FeatureKind>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator FeatureKind(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

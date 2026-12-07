// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// A value feature's type: a <c>number</c>, a <c>text</c>, one of a <c>select</c>'s options, or <c>json</c>.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<FeatureValueType>))]
public readonly partial record struct FeatureValueType(string Value) : IStringEnum<FeatureValueType>
{
    /// <summary><c>number</c></summary>
    public static FeatureValueType Number { get; } = new("number");

    /// <summary><c>text</c></summary>
    public static FeatureValueType Text { get; } = new("text");

    /// <summary><c>select</c></summary>
    public static FeatureValueType Select { get; } = new("select");

    /// <summary><c>json</c></summary>
    public static FeatureValueType Json { get; } = new("json");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "number" or "text" or "select" or "json";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>number</c></summary>
        public const string Number = "number";

        /// <summary><c>text</c></summary>
        public const string Text = "text";

        /// <summary><c>select</c></summary>
        public const string Select = "select";

        /// <summary><c>json</c></summary>
        public const string Json = "json";
    }

    static FeatureValueType IStringEnum<FeatureValueType>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator FeatureValueType(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

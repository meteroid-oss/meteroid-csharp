// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// One of the known values below, or any other string a newer API version sends.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<FeatureValueType>))]
public readonly partial record struct FeatureValueType(string Value) : IStringEnum<FeatureValueType>
{
    /// <summary><c>NUMBER</c></summary>
    public static FeatureValueType Number { get; } = new("NUMBER");

    /// <summary><c>TEXT</c></summary>
    public static FeatureValueType Text { get; } = new("TEXT");

    /// <summary><c>SELECT</c></summary>
    public static FeatureValueType Select { get; } = new("SELECT");

    /// <summary><c>JSON</c></summary>
    public static FeatureValueType Json { get; } = new("JSON");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "NUMBER" or "TEXT" or "SELECT" or "JSON";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>NUMBER</c></summary>
        public const string Number = "NUMBER";

        /// <summary><c>TEXT</c></summary>
        public const string Text = "TEXT";

        /// <summary><c>SELECT</c></summary>
        public const string Select = "SELECT";

        /// <summary><c>JSON</c></summary>
        public const string Json = "JSON";
    }

    static FeatureValueType IStringEnum<FeatureValueType>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator FeatureValueType(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

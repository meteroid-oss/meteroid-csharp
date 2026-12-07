// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What a property's value is: <c>text</c>, <c>number</c>, <c>boolean</c>, <c>date</c> (<c>YYYY-MM-DD</c>), <c>datetime</c>
/// (RFC 3339), <c>single_select</c> (one of <c>config.options</c>), <c>multi_select</c> (some of them), <c>json</c>
/// (any JSON value), <c>url</c> or <c>email</c>.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<CustomPropertyType>))]
public readonly partial record struct CustomPropertyType(string Value) : IStringEnum<CustomPropertyType>
{
    /// <summary><c>text</c></summary>
    public static CustomPropertyType Text { get; } = new("text");

    /// <summary><c>number</c></summary>
    public static CustomPropertyType Number { get; } = new("number");

    /// <summary><c>boolean</c></summary>
    public static CustomPropertyType Boolean { get; } = new("boolean");

    /// <summary><c>date</c></summary>
    public static CustomPropertyType Date { get; } = new("date");

    /// <summary><c>datetime</c></summary>
    public static CustomPropertyType Datetime { get; } = new("datetime");

    /// <summary><c>single_select</c></summary>
    public static CustomPropertyType SingleSelect { get; } = new("single_select");

    /// <summary><c>multi_select</c></summary>
    public static CustomPropertyType MultiSelect { get; } = new("multi_select");

    /// <summary><c>json</c></summary>
    public static CustomPropertyType Json { get; } = new("json");

    /// <summary><c>url</c></summary>
    public static CustomPropertyType Url { get; } = new("url");

    /// <summary><c>email</c></summary>
    public static CustomPropertyType Email { get; } = new("email");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown =>
        Value
            is "text"
                or "number"
                or "boolean"
                or "date"
                or "datetime"
                or "single_select"
                or "multi_select"
                or "json"
                or "url"
                or "email";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>text</c></summary>
        public const string Text = "text";

        /// <summary><c>number</c></summary>
        public const string Number = "number";

        /// <summary><c>boolean</c></summary>
        public const string Boolean = "boolean";

        /// <summary><c>date</c></summary>
        public const string Date = "date";

        /// <summary><c>datetime</c></summary>
        public const string Datetime = "datetime";

        /// <summary><c>single_select</c></summary>
        public const string SingleSelect = "single_select";

        /// <summary><c>multi_select</c></summary>
        public const string MultiSelect = "multi_select";

        /// <summary><c>json</c></summary>
        public const string Json = "json";

        /// <summary><c>url</c></summary>
        public const string Url = "url";

        /// <summary><c>email</c></summary>
        public const string Email = "email";
    }

    static CustomPropertyType IStringEnum<CustomPropertyType>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator CustomPropertyType(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

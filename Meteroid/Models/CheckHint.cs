// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Why an answer may not be the one meant, for a person to act on.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<CheckHint>))]
public readonly partial record struct CheckHint(string Value) : IStringEnum<CheckHint>
{
    /// <summary><c>resource_omitted</c></summary>
    public static CheckHint ResourceOmitted { get; } = new("resource_omitted");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "resource_omitted";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>resource_omitted</c></summary>
        public const string ResourceOmitted = "resource_omitted";
    }

    static CheckHint IStringEnum<CheckHint>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator CheckHint(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

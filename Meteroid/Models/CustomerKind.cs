// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// A company, or a person (B2C): a person is named by <c>first_name</c> and <c>last_name</c>, and needs a
/// billing country. <c>company</c>: a business, named by <c>name</c> (the default); <c>individual</c>: a person,
/// whose <c>name</c> is made of <c>first_name</c> and <c>last_name</c>.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<CustomerKind>))]
public readonly partial record struct CustomerKind(string Value) : IStringEnum<CustomerKind>
{
    /// <summary><c>company</c></summary>
    public static CustomerKind Company { get; } = new("company");

    /// <summary><c>individual</c></summary>
    public static CustomerKind Individual { get; } = new("individual");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "company" or "individual";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>company</c></summary>
        public const string Company = "company";

        /// <summary><c>individual</c></summary>
        public const string Individual = "individual";
    }

    static CustomerKind IStringEnum<CustomerKind>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator CustomerKind(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

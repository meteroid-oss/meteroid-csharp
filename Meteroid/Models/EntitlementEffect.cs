// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// How a row combines with the value below it.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<EntitlementEffect>))]
public readonly partial record struct EntitlementEffect(string Value) : IStringEnum<EntitlementEffect>
{
    /// <summary><c>SET</c></summary>
    public static EntitlementEffect Set { get; } = new("SET");

    /// <summary><c>ADD</c></summary>
    public static EntitlementEffect Add { get; } = new("ADD");

    /// <summary><c>RAISE_TO</c></summary>
    public static EntitlementEffect RaiseTo { get; } = new("RAISE_TO");

    /// <summary><c>CAP_AT</c></summary>
    public static EntitlementEffect CapAt { get; } = new("CAP_AT");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "SET" or "ADD" or "RAISE_TO" or "CAP_AT";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>SET</c></summary>
        public const string Set = "SET";

        /// <summary><c>ADD</c></summary>
        public const string Add = "ADD";

        /// <summary><c>RAISE_TO</c></summary>
        public const string RaiseTo = "RAISE_TO";

        /// <summary><c>CAP_AT</c></summary>
        public const string CapAt = "CAP_AT";
    }

    static EntitlementEffect IStringEnum<EntitlementEffect>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator EntitlementEffect(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

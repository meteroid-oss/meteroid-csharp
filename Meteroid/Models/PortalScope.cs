// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What a portal token may do: <c>read</c> the customer's billing state, or <c>manage</c> it too.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<PortalScope>))]
public readonly partial record struct PortalScope(string Value) : IStringEnum<PortalScope>
{
    /// <summary><c>read</c></summary>
    public static PortalScope Read { get; } = new("read");

    /// <summary><c>manage</c></summary>
    public static PortalScope Manage { get; } = new("manage");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "read" or "manage";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>read</c></summary>
        public const string Read = "read";

        /// <summary><c>manage</c></summary>
        public const string Manage = "manage";
    }

    static PortalScope IStringEnum<PortalScope>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator PortalScope(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// The order a list keyed by id reads in, by creation.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<Order>))]
public readonly partial record struct Order(string Value) : IStringEnum<Order>
{
    /// <summary><c>desc</c></summary>
    public static Order Desc { get; } = new("desc");

    /// <summary><c>asc</c></summary>
    public static Order Asc { get; } = new("asc");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "desc" or "asc";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>desc</c></summary>
        public const string Desc = "desc";

        /// <summary><c>asc</c></summary>
        public const string Asc = "asc";
    }

    static Order IStringEnum<Order>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator Order(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

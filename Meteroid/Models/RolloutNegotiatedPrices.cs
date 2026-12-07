// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// How a negotiated price moves: <c>keep_discount</c> (the target's price less the discount held),
/// <c>keep</c> (the same amount), <c>list</c> (the target's price).
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<RolloutNegotiatedPrices>))]
public readonly partial record struct RolloutNegotiatedPrices(string Value) : IStringEnum<RolloutNegotiatedPrices>
{
    /// <summary><c>keep_discount</c></summary>
    public static RolloutNegotiatedPrices KeepDiscount { get; } = new("keep_discount");

    /// <summary><c>keep</c></summary>
    public static RolloutNegotiatedPrices Keep { get; } = new("keep");

    /// <summary><c>list</c></summary>
    public static RolloutNegotiatedPrices List { get; } = new("list");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "keep_discount" or "keep" or "list";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>keep_discount</c></summary>
        public const string KeepDiscount = "keep_discount";

        /// <summary><c>keep</c></summary>
        public const string Keep = "keep";

        /// <summary><c>list</c></summary>
        public const string List = "list";
    }

    static RolloutNegotiatedPrices IStringEnum<RolloutNegotiatedPrices>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator RolloutNegotiatedPrices(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

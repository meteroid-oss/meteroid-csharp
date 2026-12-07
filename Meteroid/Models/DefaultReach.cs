// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Who a feature's default row reaches: <c>held</c>, the customers holding the feature's product
/// (every customer for a feature without one); <c>everyone</c>, every customer, product held or not.
/// Where both reach a customer, the default where held wins.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<DefaultReach>))]
public readonly partial record struct DefaultReach(string Value) : IStringEnum<DefaultReach>
{
    /// <summary><c>held</c></summary>
    public static DefaultReach Held { get; } = new("held");

    /// <summary><c>everyone</c></summary>
    public static DefaultReach Everyone { get; } = new("everyone");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "held" or "everyone";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>held</c></summary>
        public const string Held = "held";

        /// <summary><c>everyone</c></summary>
        public const string Everyone = "everyone";
    }

    static DefaultReach IStringEnum<DefaultReach>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator DefaultReach(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

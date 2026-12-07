// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Which subscriptions include a feature: the customer's (its value holds for the whole
/// customer), or only its resources' (it is answered per resource: name one).
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<IncludedBy>))]
public readonly partial record struct IncludedBy(string Value) : IStringEnum<IncludedBy>
{
    /// <summary><c>customer</c></summary>
    public static IncludedBy Customer { get; } = new("customer");

    /// <summary><c>resources</c></summary>
    public static IncludedBy Resources { get; } = new("resources");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "customer" or "resources";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>customer</c></summary>
        public const string Customer = "customer";

        /// <summary><c>resources</c></summary>
        public const string Resources = "resources";
    }

    static IncludedBy IStringEnum<IncludedBy>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator IncludedBy(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

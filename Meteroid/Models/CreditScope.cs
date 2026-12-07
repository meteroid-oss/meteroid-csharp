// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Which subscriptions promotional credit pays: any of the <c>customer</c>'s, or only the
/// <c>subscription</c> it is given on, ending with it.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<CreditScope>))]
public readonly partial record struct CreditScope(string Value) : IStringEnum<CreditScope>
{
    /// <summary><c>customer</c></summary>
    public static CreditScope Customer { get; } = new("customer");

    /// <summary><c>subscription</c></summary>
    public static CreditScope Subscription { get; } = new("subscription");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "customer" or "subscription";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>customer</c></summary>
        public const string Customer = "customer";

        /// <summary><c>subscription</c></summary>
        public const string Subscription = "subscription";
    }

    static CreditScope IStringEnum<CreditScope>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator CreditScope(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

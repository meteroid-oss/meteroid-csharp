// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// The resource a definition applies to.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<CustomPropertyEntity>))]
public readonly partial record struct CustomPropertyEntity(string Value) : IStringEnum<CustomPropertyEntity>
{
    /// <summary><c>customer</c></summary>
    public static CustomPropertyEntity Customer { get; } = new("customer");

    /// <summary><c>subscription</c></summary>
    public static CustomPropertyEntity Subscription { get; } = new("subscription");

    /// <summary><c>invoice</c></summary>
    public static CustomPropertyEntity Invoice { get; } = new("invoice");

    /// <summary><c>credit_note</c></summary>
    public static CustomPropertyEntity CreditNote { get; } = new("credit_note");

    /// <summary><c>quote</c></summary>
    public static CustomPropertyEntity Quote { get; } = new("quote");

    /// <summary><c>feature</c></summary>
    public static CustomPropertyEntity Feature { get; } = new("feature");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "customer" or "subscription" or "invoice" or "credit_note" or "quote" or "feature";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>customer</c></summary>
        public const string Customer = "customer";

        /// <summary><c>subscription</c></summary>
        public const string Subscription = "subscription";

        /// <summary><c>invoice</c></summary>
        public const string Invoice = "invoice";

        /// <summary><c>credit_note</c></summary>
        public const string CreditNote = "credit_note";

        /// <summary><c>quote</c></summary>
        public const string Quote = "quote";

        /// <summary><c>feature</c></summary>
        public const string Feature = "feature";
    }

    static CustomPropertyEntity IStringEnum<CustomPropertyEntity>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator CustomPropertyEntity(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

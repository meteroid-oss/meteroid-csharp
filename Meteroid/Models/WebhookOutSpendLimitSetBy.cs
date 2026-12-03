// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Who set a spend limit: you, or the customer from the portal (or you on their behalf).
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<WebhookOutSpendLimitSetBy>))]
public readonly partial record struct WebhookOutSpendLimitSetBy(string Value) : IStringEnum<WebhookOutSpendLimitSetBy>
{
    /// <summary><c>tenant</c></summary>
    public static WebhookOutSpendLimitSetBy Tenant { get; } = new("tenant");

    /// <summary><c>customer</c></summary>
    public static WebhookOutSpendLimitSetBy Customer { get; } = new("customer");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "tenant" or "customer";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>tenant</c></summary>
        public const string Tenant = "tenant";

        /// <summary><c>customer</c></summary>
        public const string Customer = "customer";
    }

    static WebhookOutSpendLimitSetBy IStringEnum<WebhookOutSpendLimitSetBy>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator WebhookOutSpendLimitSetBy(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Who made a change: <c>system</c> (Meteroid itself), a dashboard <c>user</c>, an <c>api_key</c>, a
/// <c>customer</c> in its portal, a <c>quote_recipient</c>, or an <c>oauth_app</c> acting for a connected
/// account.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<ActorKind>))]
public readonly partial record struct ActorKind(string Value) : IStringEnum<ActorKind>
{
    /// <summary><c>system</c></summary>
    public static ActorKind System { get; } = new("system");

    /// <summary><c>user</c></summary>
    public static ActorKind User { get; } = new("user");

    /// <summary><c>api_key</c></summary>
    public static ActorKind ApiKey { get; } = new("api_key");

    /// <summary><c>customer</c></summary>
    public static ActorKind Customer { get; } = new("customer");

    /// <summary><c>quote_recipient</c></summary>
    public static ActorKind QuoteRecipient { get; } = new("quote_recipient");

    /// <summary><c>oauth_app</c></summary>
    public static ActorKind OauthApp { get; } = new("oauth_app");

    /// <summary><c>workflow</c></summary>
    public static ActorKind Workflow { get; } = new("workflow");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown =>
        Value is "system" or "user" or "api_key" or "customer" or "quote_recipient" or "oauth_app" or "workflow";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>system</c></summary>
        public const string System = "system";

        /// <summary><c>user</c></summary>
        public const string User = "user";

        /// <summary><c>api_key</c></summary>
        public const string ApiKey = "api_key";

        /// <summary><c>customer</c></summary>
        public const string Customer = "customer";

        /// <summary><c>quote_recipient</c></summary>
        public const string QuoteRecipient = "quote_recipient";

        /// <summary><c>oauth_app</c></summary>
        public const string OauthApp = "oauth_app";

        /// <summary><c>workflow</c></summary>
        public const string Workflow = "workflow";
    }

    static ActorKind IStringEnum<ActorKind>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator ActorKind(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

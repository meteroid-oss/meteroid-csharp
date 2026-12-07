// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Who changed something: a user, the customer, an API key, an OAuth app, or Meteroid itself.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<EventActorType>))]
public readonly partial record struct EventActorType(string Value) : IStringEnum<EventActorType>
{
    /// <summary><c>user</c></summary>
    public static EventActorType User { get; } = new("user");

    /// <summary><c>customer</c></summary>
    public static EventActorType Customer { get; } = new("customer");

    /// <summary><c>system</c></summary>
    public static EventActorType System { get; } = new("system");

    /// <summary><c>api_key</c></summary>
    public static EventActorType ApiKey { get; } = new("api_key");

    /// <summary><c>oauth_app</c></summary>
    public static EventActorType OauthApp { get; } = new("oauth_app");

    /// <summary><c>workflow</c></summary>
    public static EventActorType Workflow { get; } = new("workflow");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "user" or "customer" or "system" or "api_key" or "oauth_app" or "workflow";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>user</c></summary>
        public const string User = "user";

        /// <summary><c>customer</c></summary>
        public const string Customer = "customer";

        /// <summary><c>system</c></summary>
        public const string System = "system";

        /// <summary><c>api_key</c></summary>
        public const string ApiKey = "api_key";

        /// <summary><c>oauth_app</c></summary>
        public const string OauthApp = "oauth_app";

        /// <summary><c>workflow</c></summary>
        public const string Workflow = "workflow";
    }

    static EventActorType IStringEnum<EventActorType>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator EventActorType(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

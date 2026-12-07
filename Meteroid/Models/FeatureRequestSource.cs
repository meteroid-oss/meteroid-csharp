// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Where the request was made.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<FeatureRequestSource>))]
public readonly partial record struct FeatureRequestSource(string Value) : IStringEnum<FeatureRequestSource>
{
    /// <summary><c>dashboard</c></summary>
    public static FeatureRequestSource Dashboard { get; } = new("dashboard");

    /// <summary><c>api</c></summary>
    public static FeatureRequestSource Api { get; } = new("api");

    /// <summary><c>client</c></summary>
    public static FeatureRequestSource Client { get; } = new("client");

    /// <summary><c>portal</c></summary>
    public static FeatureRequestSource Portal { get; } = new("portal");

    /// <summary><c>license</c></summary>
    public static FeatureRequestSource License { get; } = new("license");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "dashboard" or "api" or "client" or "portal" or "license";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>dashboard</c></summary>
        public const string Dashboard = "dashboard";

        /// <summary><c>api</c></summary>
        public const string Api = "api";

        /// <summary><c>client</c></summary>
        public const string Client = "client";

        /// <summary><c>portal</c></summary>
        public const string Portal = "portal";

        /// <summary><c>license</c></summary>
        public const string License = "license";
    }

    static FeatureRequestSource IStringEnum<FeatureRequestSource>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator FeatureRequestSource(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

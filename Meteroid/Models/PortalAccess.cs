// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What a customer may do with a subscription in the customer portal: <c>allowed</c>; <c>ask_team</c>,
/// shown, the customer is sent to your team; <c>hidden</c>.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<PortalAccess>))]
public readonly partial record struct PortalAccess(string Value) : IStringEnum<PortalAccess>
{
    /// <summary><c>allowed</c></summary>
    public static PortalAccess Allowed { get; } = new("allowed");

    /// <summary><c>ask_team</c></summary>
    public static PortalAccess AskTeam { get; } = new("ask_team");

    /// <summary><c>hidden</c></summary>
    public static PortalAccess Hidden { get; } = new("hidden");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "allowed" or "ask_team" or "hidden";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>allowed</c></summary>
        public const string Allowed = "allowed";

        /// <summary><c>ask_team</c></summary>
        public const string AskTeam = "ask_team";

        /// <summary><c>hidden</c></summary>
        public const string Hidden = "hidden";
    }

    static PortalAccess IStringEnum<PortalAccess>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator PortalAccess(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

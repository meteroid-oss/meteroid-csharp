// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// One of the known values below, or any other string a newer API version sends.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<RolloutKind>))]
public readonly partial record struct RolloutKind(string Value) : IStringEnum<RolloutKind>
{
    /// <summary><c>version_move</c></summary>
    public static RolloutKind VersionMove { get; } = new("version_move");

    /// <summary><c>plan_move</c></summary>
    public static RolloutKind PlanMove { get; } = new("plan_move");

    /// <summary><c>indexation</c></summary>
    public static RolloutKind Indexation { get; } = new("indexation");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "version_move" or "plan_move" or "indexation";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>version_move</c></summary>
        public const string VersionMove = "version_move";

        /// <summary><c>plan_move</c></summary>
        public const string PlanMove = "plan_move";

        /// <summary><c>indexation</c></summary>
        public const string Indexation = "indexation";
    }

    static RolloutKind IStringEnum<RolloutKind>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator RolloutKind(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

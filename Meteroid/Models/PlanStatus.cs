// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Where a plan is in its life: <c>draft</c>, never published; <c>active</c>, published and sold;
/// <c>inactive</c>, published but off pricing pages and checkout links (no v2 write sets it);
/// <c>archived</c>, no longer sold, its subscriptions keeping it.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<PlanStatus>))]
public readonly partial record struct PlanStatus(string Value) : IStringEnum<PlanStatus>
{
    /// <summary><c>draft</c></summary>
    public static PlanStatus Draft { get; } = new("draft");

    /// <summary><c>active</c></summary>
    public static PlanStatus Active { get; } = new("active");

    /// <summary><c>inactive</c></summary>
    public static PlanStatus Inactive { get; } = new("inactive");

    /// <summary><c>archived</c></summary>
    public static PlanStatus Archived { get; } = new("archived");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "draft" or "active" or "inactive" or "archived";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>draft</c></summary>
        public const string Draft = "draft";

        /// <summary><c>active</c></summary>
        public const string Active = "active";

        /// <summary><c>inactive</c></summary>
        public const string Inactive = "inactive";

        /// <summary><c>archived</c></summary>
        public const string Archived = "archived";
    }

    static PlanStatus IStringEnum<PlanStatus>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator PlanStatus(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

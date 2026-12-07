// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What a change of a rate card was: <c>created</c>, <c>rates_set</c> (a batch of rates and removals),
/// <c>updated</c> (renamed, or what unmatched usage does changed), <c>archived</c> or <c>unarchived</c>.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<RateCardChangeKind>))]
public readonly partial record struct RateCardChangeKind(string Value) : IStringEnum<RateCardChangeKind>
{
    /// <summary><c>created</c></summary>
    public static RateCardChangeKind Created { get; } = new("created");

    /// <summary><c>rates_set</c></summary>
    public static RateCardChangeKind RatesSet { get; } = new("rates_set");

    /// <summary><c>updated</c></summary>
    public static RateCardChangeKind Updated { get; } = new("updated");

    /// <summary><c>archived</c></summary>
    public static RateCardChangeKind Archived { get; } = new("archived");

    /// <summary><c>unarchived</c></summary>
    public static RateCardChangeKind Unarchived { get; } = new("unarchived");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "created" or "rates_set" or "updated" or "archived" or "unarchived";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>created</c></summary>
        public const string Created = "created";

        /// <summary><c>rates_set</c></summary>
        public const string RatesSet = "rates_set";

        /// <summary><c>updated</c></summary>
        public const string Updated = "updated";

        /// <summary><c>archived</c></summary>
        public const string Archived = "archived";

        /// <summary><c>unarchived</c></summary>
        public const string Unarchived = "unarchived";
    }

    static RateCardChangeKind IStringEnum<RateCardChangeKind>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator RateCardChangeKind(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

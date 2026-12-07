// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// What an item of a card prices: <c>base</c>, the fixed fees billed on the card's period, summed;
/// <c>per_seat</c>, per seat of a managed quantity; <c>usage</c>, metered usage; <c>one_time</c>, a fee billed
/// once; <c>credit_pack</c>, a pack of credit; <c>recurring</c>, a fixed fee billed on its own period.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<ExtraKind>))]
public readonly partial record struct ExtraKind(string Value) : IStringEnum<ExtraKind>
{
    /// <summary><c>base</c></summary>
    public static ExtraKind Base { get; } = new("base");

    /// <summary><c>per_seat</c></summary>
    public static ExtraKind PerSeat { get; } = new("per_seat");

    /// <summary><c>usage</c></summary>
    public static ExtraKind Usage { get; } = new("usage");

    /// <summary><c>one_time</c></summary>
    public static ExtraKind OneTime { get; } = new("one_time");

    /// <summary><c>credit_pack</c></summary>
    public static ExtraKind CreditPack { get; } = new("credit_pack");

    /// <summary><c>recurring</c></summary>
    public static ExtraKind Recurring { get; } = new("recurring");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown => Value is "base" or "per_seat" or "usage" or "one_time" or "credit_pack" or "recurring";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>base</c></summary>
        public const string Base = "base";

        /// <summary><c>per_seat</c></summary>
        public const string PerSeat = "per_seat";

        /// <summary><c>usage</c></summary>
        public const string Usage = "usage";

        /// <summary><c>one_time</c></summary>
        public const string OneTime = "one_time";

        /// <summary><c>credit_pack</c></summary>
        public const string CreditPack = "credit_pack";

        /// <summary><c>recurring</c></summary>
        public const string Recurring = "recurring";
    }

    static ExtraKind IStringEnum<ExtraKind>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator ExtraKind(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

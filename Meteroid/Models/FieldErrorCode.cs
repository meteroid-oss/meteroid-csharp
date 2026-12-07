// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Why a field is refused. New codes may be added without a new <c>Meteroid-Version</c>: a client
/// reads one it does not know as <c>invalid</c>.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<FieldErrorCode>))]
public readonly partial record struct FieldErrorCode(string Value) : IStringEnum<FieldErrorCode>
{
    /// <summary><c>required</c></summary>
    public static FieldErrorCode Required { get; } = new("required");

    /// <summary><c>invalid</c></summary>
    public static FieldErrorCode Invalid { get; } = new("invalid");

    /// <summary><c>unknown</c></summary>
    public static FieldErrorCode Unknown { get; } = new("unknown");

    /// <summary><c>not_found</c></summary>
    public static FieldErrorCode NotFound { get; } = new("not_found");

    /// <summary><c>archived</c></summary>
    public static FieldErrorCode Archived { get; } = new("archived");

    /// <summary><c>ambiguous</c></summary>
    public static FieldErrorCode Ambiguous { get; } = new("ambiguous");

    /// <summary><c>duplicate</c></summary>
    public static FieldErrorCode Duplicate { get; } = new("duplicate");

    /// <summary><c>not_expressible</c></summary>
    public static FieldErrorCode NotExpressible { get; } = new("not_expressible");

    /// <summary><c>preset_conflict</c></summary>
    public static FieldErrorCode PresetConflict { get; } = new("preset_conflict");

    /// <summary><c>when_refused</c></summary>
    public static FieldErrorCode WhenRefused { get; } = new("when_refused");

    /// <summary><c>not_redeemable</c></summary>
    public static FieldErrorCode NotRedeemable { get; } = new("not_redeemable");

    /// <summary><c>already_redeemed</c></summary>
    public static FieldErrorCode AlreadyRedeemed { get; } = new("already_redeemed");

    /// <summary><c>already_applied</c></summary>
    public static FieldErrorCode AlreadyApplied { get; } = new("already_applied");

    /// <summary><c>not_eligible</c></summary>
    public static FieldErrorCode NotEligible { get; } = new("not_eligible");

    /// <summary><c>not_applicable</c></summary>
    public static FieldErrorCode NotApplicable { get; } = new("not_applicable");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown =>
        Value
            is "required"
                or "invalid"
                or "unknown"
                or "not_found"
                or "archived"
                or "ambiguous"
                or "duplicate"
                or "not_expressible"
                or "preset_conflict"
                or "when_refused"
                or "not_redeemable"
                or "already_redeemed"
                or "already_applied"
                or "not_eligible"
                or "not_applicable";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>required</c></summary>
        public const string Required = "required";

        /// <summary><c>invalid</c></summary>
        public const string Invalid = "invalid";

        /// <summary><c>unknown</c></summary>
        public const string Unknown = "unknown";

        /// <summary><c>not_found</c></summary>
        public const string NotFound = "not_found";

        /// <summary><c>archived</c></summary>
        public const string Archived = "archived";

        /// <summary><c>ambiguous</c></summary>
        public const string Ambiguous = "ambiguous";

        /// <summary><c>duplicate</c></summary>
        public const string Duplicate = "duplicate";

        /// <summary><c>not_expressible</c></summary>
        public const string NotExpressible = "not_expressible";

        /// <summary><c>preset_conflict</c></summary>
        public const string PresetConflict = "preset_conflict";

        /// <summary><c>when_refused</c></summary>
        public const string WhenRefused = "when_refused";

        /// <summary><c>not_redeemable</c></summary>
        public const string NotRedeemable = "not_redeemable";

        /// <summary><c>already_redeemed</c></summary>
        public const string AlreadyRedeemed = "already_redeemed";

        /// <summary><c>already_applied</c></summary>
        public const string AlreadyApplied = "already_applied";

        /// <summary><c>not_eligible</c></summary>
        public const string NotEligible = "not_eligible";

        /// <summary><c>not_applicable</c></summary>
        public const string NotApplicable = "not_applicable";
    }

    static FieldErrorCode IStringEnum<FieldErrorCode>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator FieldErrorCode(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

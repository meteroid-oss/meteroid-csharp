// this file is @generated
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System.Text.Json.Serialization;

namespace Meteroid.Models;

/// <summary>
/// Who issued it, and why: <c>manual</c>, an operator's goodwill credit; <c>correction</c>, an operator
/// correcting what was billed; <c>amendment</c>, <c>plan_change</c> and <c>cancellation</c>, Meteroid for a
/// subscription change it settled; <c>late_pack</c>, a credit pack billed late, given back;
/// <c>unapplied_change</c>, a scheduled change that did not apply, given back; <c>void</c>, its invoice
/// voided.
/// </summary>
/// <param name="Value">The JSON value.</param>
[JsonConverter(typeof(StringEnumConverter<CreditNoteOrigin>))]
public readonly partial record struct CreditNoteOrigin(string Value) : IStringEnum<CreditNoteOrigin>
{
    /// <summary><c>manual</c></summary>
    public static CreditNoteOrigin Manual { get; } = new("manual");

    /// <summary><c>amendment</c></summary>
    public static CreditNoteOrigin Amendment { get; } = new("amendment");

    /// <summary><c>plan_change</c></summary>
    public static CreditNoteOrigin PlanChange { get; } = new("plan_change");

    /// <summary><c>cancellation</c></summary>
    public static CreditNoteOrigin Cancellation { get; } = new("cancellation");

    /// <summary><c>late_pack</c></summary>
    public static CreditNoteOrigin LatePack { get; } = new("late_pack");

    /// <summary><c>unapplied_change</c></summary>
    public static CreditNoteOrigin UnappliedChange { get; } = new("unapplied_change");

    /// <summary><c>void</c></summary>
    public static CreditNoteOrigin Void { get; } = new("void");

    /// <summary><c>correction</c></summary>
    public static CreditNoteOrigin Correction { get; } = new("correction");

    /// <summary>Whether this SDK version knows the value.</summary>
    public bool IsKnown =>
        Value
            is "manual"
                or "amendment"
                or "plan_change"
                or "cancellation"
                or "late_pack"
                or "unapplied_change"
                or "void"
                or "correction";

    /// <summary>The known values as constants, to <c>switch</c> on <see cref="Value"/>.</summary>
    public static class Values
    {
        /// <summary><c>manual</c></summary>
        public const string Manual = "manual";

        /// <summary><c>amendment</c></summary>
        public const string Amendment = "amendment";

        /// <summary><c>plan_change</c></summary>
        public const string PlanChange = "plan_change";

        /// <summary><c>cancellation</c></summary>
        public const string Cancellation = "cancellation";

        /// <summary><c>late_pack</c></summary>
        public const string LatePack = "late_pack";

        /// <summary><c>unapplied_change</c></summary>
        public const string UnappliedChange = "unapplied_change";

        /// <summary><c>void</c></summary>
        public const string Void = "void";

        /// <summary><c>correction</c></summary>
        public const string Correction = "correction";
    }

    static CreditNoteOrigin IStringEnum<CreditNoteOrigin>.FromValue(string value) => new(value);

    /// <summary>The value <paramref name="value"/>, known or not.</summary>
    /// <param name="value">The JSON value.</param>
    public static implicit operator CreditNoteOrigin(string value) => new(value);

    /// <inheritdoc/>
    public override string ToString() => Value ?? string.Empty;
}

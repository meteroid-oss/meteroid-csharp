// this file is @generated
#pragma warning disable CS0612, CS0618 // generated code may use deprecated API
#pragma warning disable CA1707, CA1711, CA1716, CA1720 // identifiers follow the API's own names
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using Meteroid.Models;

namespace Meteroid;

/// <summary>Query and header parameters of <see cref="InvoicesApi.ListAsync"/>.</summary>
public sealed record InvoicesListOptions
{
    /// <summary>
    /// Only this customer's: its id or external id.
    /// </summary>
    public string? Customer { get; init; }

    /// <summary>
    /// Only this subscription's, by id or external id; with the consolidated invoices its drafts
    /// were merged into.
    /// </summary>
    public string? Subscription { get; init; }

    /// <summary>
    /// Only those in one of these statuses: repeat the parameter for several
    /// (<c>?status=draft&amp;status=finalized</c>).
    /// </summary>
    public List<InvoiceStatus>? Status { get; init; }

    /// <summary>
    /// Only those in one of these payment statuses; repeat the parameter for several.
    /// </summary>
    public List<PaymentStatus>? PaymentStatus { get; init; }

    /// <summary>
    /// ISO 4217, like <c>EUR</c>.
    /// </summary>
    public string? Currency { get; init; }

    /// <summary>
    /// Only those finalized after this moment (RFC 3339).
    /// </summary>
    public DateTimeOffset? IssuedAfter { get; init; }

    /// <summary>
    /// Only those whose <c>updated_at</c> is after this moment (RFC 3339): created or changed since,
    /// a draft's every edit included. A change can commit under a time earlier than one already
    /// read: ask from the latest <c>updated_at</c> read minus 5 minutes, and skip what reads again
    /// unchanged.
    /// </summary>
    public DateTimeOffset? UpdatedAfter { get; init; }

    /// <summary>
    /// Only those created after this moment (RFC 3339).
    /// </summary>
    public DateTimeOffset? CreatedAfter { get; init; }

    /// <summary>
    /// Only those created before this moment (RFC 3339).
    /// </summary>
    public DateTimeOffset? CreatedBefore { get; init; }

    /// <summary>
    /// How many items, 1 to 100; 20 by default.
    /// </summary>
    public int? Limit { get; init; }

    /// <summary>
    /// The <c>next_cursor</c> of the previous page; omit it for the first page. Send it back as is, with the same filters and <c>order</c>: pages never repeat or skip an item as the list changes. A cursor from another list is refused (<c>422 validation_failed</c>, <c>invalid</c> at <c>after</c>).
    /// </summary>
    public string? After { get; init; }

    /// <summary>
    /// <c>desc</c>, newest first (the default), or <c>asc</c>, oldest first.
    /// </summary>
    public Order? Order { get; init; }
}

# Meteroid .NET SDK

The official C# / .NET SDK for [Meteroid](https://meteroid.com), the open-source billing and pricing platform. Meteroid manages subscriptions, usage-based billing and metering, invoicing and revenue analytics; this library calls its REST API and verifies its webhooks, against Meteroid Cloud (`https://api.meteroid.com`) or a self-hosted instance.

[Website](https://meteroid.com) · [Documentation](https://docs.meteroid.com) · [API reference](https://docs.meteroid.com/api-reference) · [Meteroid on GitHub](https://github.com/meteroid-oss/meteroid)

This is the SDK of Meteroid's API v2 (`/api/v2`), from 1.0.0. The API v1 SDK is maintained on the [`v1` branch](https://github.com/meteroid-oss/meteroid-csharp/tree/v1), released as 0.x.

## Install

```sh
dotnet add package Meteroid
```

Targets .NET 8, trimming and native AOT safe. Every method of the API is listed in
[api.md](api.md).

## Usage

```csharp
using Meteroid;

using var client = new MeteroidClient("your-api-key");

var addOn = await client.AddOns.RetrieveAsync("id_or_code");
Console.WriteLine(addOn);
```

`new MeteroidClient()` reads the key from `METEROID_API_KEY`, and `METEROID_BASE_URL`
overrides the base URL; what you pass, in the constructor or in `MeteroidClientOptions`, wins.
When the API declares no default base URL, set `BaseUrl` or `METEROID_BASE_URL`: the constructor
throws a `MeteroidException` otherwise.
Create one client and reuse it: it is thread-safe and pools connections. To send requests through
your own `HttpClient`, pass it first: `new MeteroidClient(httpClient, "your-api-key")`.

Resources hang off the client as properties. Every method is async and takes an optional
`RequestOptions` (headers, timeout, retries, idempotency key) and a `CancellationToken`. Models
are records with `init` properties, compared by value:

```csharp
using Meteroid.Models;

var cancellationReasonRecorded = await client.CancellationFlow.SubmitReasonAsync("id", new CancellationReasonInput { Reason = "reason" });
```

Properties this SDK version does not know are kept in `AdditionalProperties` and sent back.
Unions are abstract records to match on, and enums keep unknown values too (`IsKnown`); `switch`
on `status.Value` with the `Status.Values` constants.

## Errors

Everything the SDK throws derives from `MeteroidException`:

```csharp
try
{
    await client.AddOns.RetrieveAsync("id_or_code");
}
catch (NotFoundException e)
{
    Console.WriteLine($"{e.StatusCode} {e.RequestId}: {e.Error}");
}
catch (ApiTimeoutException) { /* no response in time, after the retries */ }
catch (ApiConnectionException) { /* the API could not be reached */ }
```

Error responses are `ApiException`s, as a subclass per status (`BadRequestException`,
`UnauthorizedException`, `NotFoundException`, `RateLimitException`, `ServerErrorException`...),
with the raw `Body`, the `Headers`, and `Error`: the body parsed as the error model the operation
declares for the status, else a `JsonElement`. `GetError<T>()` parses it as any model. A
successful response the SDK cannot read throws an `ApiDecodeException`.

## Retries and timeouts

Connection errors, timeouts, 408, 429 and 5xx responses are retried twice with jittered backoff
(0.5s, then 1s), honoring `Retry-After` and `retry-after-ms` up to a minute (the backoff
otherwise), when the request is idempotent or carries an `Idempotency-Key`, and 429 responses of
every request. Each attempt times out after 60 seconds.

```csharp
var client = new MeteroidClient(options: new() { MaxRetries = 5, Timeout = TimeSpan.FromSeconds(20) });
await client.AddOns.RetrieveAsync("id_or_code", requestOptions: new RequestOptions { MaxRetries = 0, Timeout = TimeSpan.FromSeconds(5) });
```

## Pagination

The method of a paginated operation returns a pager. `await` it for the first page, which has the
properties of the response body, the page's `Items`, `HasNextPage` and `GetNextPageAsync()`;
`await foreach` over it (or over a page) yields every item, fetching the pages as it goes:

```csharp
var page = await client.AddOns.ListAsync();
Console.WriteLine(page.NextCursor);
foreach (var addOn in page.Items)
{
    Console.WriteLine(addOn);
}
if (page.HasNextPage)
{
    page = await page.GetNextPageAsync();
}

await foreach (var addOn in client.AddOns.ListAsync())
{
    Console.WriteLine(addOn);
}

await foreach (var each in client.AddOns.ListAsync().AsPagesAsync())
{
    Console.WriteLine(each.Items.Count);
}
```

`page.Body` is the decoded body itself, with the properties a paging member (`Items`, `Body`,
`HasNextPage`...) shadows on the page. The `CancellationToken` of the call also cancels the
requests of the following pages; `WithCancellation(token)` adds one to an enumeration.

## Downloads

Binary responses come as a `BinaryResponse`, returned once the headers arrive. Read the body
whole, to a file, or as it streams in, disposing of it after use:

```csharp
byte[] data = await client.CreditNotes.DownloadPdfAsync("id").ReadAsBytesAsync();
await client.CreditNotes.DownloadPdfAsync("id").WriteToFileAsync("download.bin");
await using var file = await client.CreditNotes.DownloadPdfAsync("id");
var stream = await file.OpenStreamAsync(); // file.Headers, ContentType, ContentLength
```

The timeout covers the wait for the headers, then each read, not the whole download.

## Raw responses

`WithRawResponse` returns the status and headers with the decoded body:

```csharp
var response = await client.AddOns.WithRawResponse.RetrieveAsync("id_or_code");
Console.WriteLine($"{response.StatusCode} {response.RequestId}");
```

## Tests

`IMeteroidClient` and an interface per resource let you substitute a fake. Each call is an
`Activity` of the `Meteroid` `ActivitySource`, for OpenTelemetry.

_Generated by [perseid](https://github.com/meteroid-oss/perseid)._

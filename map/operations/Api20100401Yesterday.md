<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401Yesterday — operations

Accessor: `client.Api20100401Yesterday` · Source: `src/TwilioSdk/Api/Api20100401Yesterday.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListUsageRecordYesterday

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListUsageRecordYesterday(ListUsageRecordYesterdayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Query params (wire ← C#)**: `Category` ← `Category`, `StartDate` ← `StartDate`, `EndDate` ← `EndDate`, `IncludeSubaccounts` ← `IncludeSubaccounts`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListUsageRecordYesterdayResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListUsageRecordYesterdayRequest` | `src/TwilioSdk/Requests/Api20100401Yesterday/ListUsageRecordYesterdayRequest.cs` |
| `ListUsageRecordYesterdayResponse` | `src/TwilioSdk/Models/ListUsageRecordYesterdayResponse.cs` |


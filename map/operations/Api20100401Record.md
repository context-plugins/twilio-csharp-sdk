<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401Record — operations

Accessor: `client.Api20100401Record` · Source: `src/TwilioSdk/Api/Api20100401Record.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListUsageRecord

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListUsageRecord(ListUsageRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Query params (wire ← C#)**: `Category` ← `Category`, `StartDate` ← `StartDate`, `EndDate` ← `EndDate`, `IncludeSubaccounts` ← `IncludeSubaccounts`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListUsageRecordResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListUsageRecordRequest` | `src/TwilioSdk/Requests/Api20100401Record/ListUsageRecordRequest.cs` |
| `ListUsageRecordResponse` | `src/TwilioSdk/Models/ListUsageRecordResponse.cs` |


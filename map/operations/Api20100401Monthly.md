<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401Monthly — operations

Accessor: `client.Api20100401Monthly` · Source: `src/TwilioSdk/Api/Api20100401Monthly.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListUsageRecordMonthly

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListUsageRecordMonthly(ListUsageRecordMonthlyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Query params (wire ← C#)**: `Category` ← `Category`, `StartDate` ← `StartDate`, `EndDate` ← `EndDate`, `IncludeSubaccounts` ← `IncludeSubaccounts`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListUsageRecordMonthlyResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListUsageRecordMonthlyRequest` | `src/TwilioSdk/Requests/Api20100401Monthly/ListUsageRecordMonthlyRequest.cs` |
| `ListUsageRecordMonthlyResponse` | `src/TwilioSdk/Models/ListUsageRecordMonthlyResponse.cs` |


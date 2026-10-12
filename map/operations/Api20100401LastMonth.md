<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401LastMonth — operations

Accessor: `client.Api20100401LastMonth` · Source: `src/TwilioSdk/Api/Api20100401LastMonth.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListUsageRecordLastMonth

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListUsageRecordLastMonth(ListUsageRecordLastMonthRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Query params (wire ← C#)**: `Category` ← `Category`, `StartDate` ← `StartDate`, `EndDate` ← `EndDate`, `IncludeSubaccounts` ← `IncludeSubaccounts`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListUsageRecordLastMonthResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListUsageRecordLastMonthRequest` | `src/TwilioSdk/Requests/Api20100401LastMonth/ListUsageRecordLastMonthRequest.cs` |
| `ListUsageRecordLastMonthResponse` | `src/TwilioSdk/Models/ListUsageRecordLastMonthResponse.cs` |


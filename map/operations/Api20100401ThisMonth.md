<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401ThisMonth — operations

Accessor: `client.Api20100401ThisMonth` · Source: `src/TwilioSdk/Api/Api20100401ThisMonth.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListUsageRecordThisMonth

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListUsageRecordThisMonth(ListUsageRecordThisMonthRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Query params (wire ← C#)**: `Category` ← `Category`, `StartDate` ← `StartDate`, `EndDate` ← `EndDate`, `IncludeSubaccounts` ← `IncludeSubaccounts`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListUsageRecordThisMonthResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListUsageRecordThisMonthRequest` | `src/TwilioSdk/Requests/Api20100401ThisMonth/ListUsageRecordThisMonthRequest.cs` |
| `ListUsageRecordThisMonthResponse` | `src/TwilioSdk/Models/ListUsageRecordThisMonthResponse.cs` |


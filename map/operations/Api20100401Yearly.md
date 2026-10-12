<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401Yearly — operations

Accessor: `client.Api20100401Yearly` · Source: `src/TwilioSdk/Api/Api20100401Yearly.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListUsageRecordYearly

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListUsageRecordYearly(ListUsageRecordYearlyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Query params (wire ← C#)**: `Category` ← `Category`, `StartDate` ← `StartDate`, `EndDate` ← `EndDate`, `IncludeSubaccounts` ← `IncludeSubaccounts`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListUsageRecordYearlyResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListUsageRecordYearlyRequest` | `src/TwilioSdk/Requests/Api20100401Yearly/ListUsageRecordYearlyRequest.cs` |
| `ListUsageRecordYearlyResponse` | `src/TwilioSdk/Models/ListUsageRecordYearlyResponse.cs` |


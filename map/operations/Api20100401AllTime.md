<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401AllTime — operations

Accessor: `client.Api20100401AllTime` · Source: `src/TwilioSdk/Api/Api20100401AllTime.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListUsageRecordAllTime

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListUsageRecordAllTime(ListUsageRecordAllTimeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Query params (wire ← C#)**: `Category` ← `Category`, `StartDate` ← `StartDate`, `EndDate` ← `EndDate`, `IncludeSubaccounts` ← `IncludeSubaccounts`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListUsageRecordAllTimeResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListUsageRecordAllTimeRequest` | `src/TwilioSdk/Requests/Api20100401AllTime/ListUsageRecordAllTimeRequest.cs` |
| `ListUsageRecordAllTimeResponse` | `src/TwilioSdk/Models/ListUsageRecordAllTimeResponse.cs` |


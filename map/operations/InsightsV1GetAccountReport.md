<!-- Generated file — do not edit; regenerated with the SDK. -->

# InsightsV1GetAccountReport — operations

Accessor: `client.InsightsV1GetAccountReport` · Source: `src/TwilioSdk/Api/InsightsV1GetAccountReport.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchAccountReport

- **Server group**: `Default14`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchAccountReport(FetchAccountReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ReportId`
- **Returns**: `InsightsV2AccountReport`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchAccountReportRequest` | `src/TwilioSdk/Requests/InsightsV1GetAccountReport/FetchAccountReportRequest.cs` |
| `InsightsV2AccountReport` | `src/TwilioSdk/Models/InsightsV2AccountReport.cs` |


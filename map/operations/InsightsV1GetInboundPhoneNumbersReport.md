<!-- Generated file — do not edit; regenerated with the SDK. -->

# InsightsV1GetInboundPhoneNumbersReport — operations

Accessor: `client.InsightsV1GetInboundPhoneNumbersReport` · Source: `src/TwilioSdk/Api/InsightsV1GetInboundPhoneNumbersReport.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListInboundPhoneNumbersReport

- **Server group**: `Default14`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListInboundPhoneNumbersReport(ListInboundPhoneNumbersReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ReportId`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListInboundPhoneNumbersReports`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListInboundPhoneNumbersReportRequest` | `src/TwilioSdk/Requests/InsightsV1GetInboundPhoneNumbersReport/ListInboundPhoneNumbersReportRequest.cs` |
| `ListInboundPhoneNumbersReports` | `src/TwilioSdk/Models/ListInboundPhoneNumbersReports.cs` |


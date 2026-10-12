<!-- Generated file — do not edit; regenerated with the SDK. -->

# InsightsV1GetOutboundPhoneNumbersReport — operations

Accessor: `client.InsightsV1GetOutboundPhoneNumbersReport` · Source: `src/TwilioSdk/Api/InsightsV1GetOutboundPhoneNumbersReport.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListOutboundPhoneNumbersReport

- **Server group**: `Default14`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListOutboundPhoneNumbersReport(ListOutboundPhoneNumbersReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ReportId`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListOutboundPhoneNumbersReports`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListOutboundPhoneNumbersReportRequest` | `src/TwilioSdk/Requests/InsightsV1GetOutboundPhoneNumbersReport/ListOutboundPhoneNumbersReportRequest.cs` |
| `ListOutboundPhoneNumbersReports` | `src/TwilioSdk/Models/ListOutboundPhoneNumbersReports.cs` |


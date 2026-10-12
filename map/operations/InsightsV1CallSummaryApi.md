<!-- Generated file — do not edit; regenerated with the SDK. -->

# InsightsV1CallSummaryApi — operations

Accessor: `client.InsightsV1CallSummaryApi` · Source: `src/TwilioSdk/Api/InsightsV1CallSummaryApi.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchSummary

- **Server group**: `Default14`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchSummary(FetchSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CallSid`
- **Query params (wire ← C#)**: `ProcessingState` ← `ProcessingState`
- **Returns**: `InsightsV1CallSummary`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchSummaryRequest` | `src/TwilioSdk/Requests/InsightsV1CallSummaryApi/FetchSummaryRequest.cs` |
| `SummaryEnumProcessingState` | `src/TwilioSdk/Models/Enums/SummaryEnumProcessingState.cs` |
| `InsightsV1CallSummary` | `src/TwilioSdk/Models/InsightsV1CallSummary.cs` |


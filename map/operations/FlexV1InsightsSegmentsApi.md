<!-- Generated file — do not edit; regenerated with the SDK. -->

# FlexV1InsightsSegmentsApi — operations

Accessor: `client.FlexV1InsightsSegmentsApi` · Source: `src/TwilioSdk/Api/FlexV1InsightsSegmentsApi.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListInsightsSegments

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListInsightsSegments(ListInsightsSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `SegmentId` ← `SegmentId`, `ReservationId` ← `ReservationId`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListInsightsSegmentsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListInsightsSegmentsRequest` | `src/TwilioSdk/Requests/FlexV1InsightsSegmentsApi/ListInsightsSegmentsRequest.cs` |
| `ListInsightsSegmentsResponse` | `src/TwilioSdk/Models/ListInsightsSegmentsResponse.cs` |


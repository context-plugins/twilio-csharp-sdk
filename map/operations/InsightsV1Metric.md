<!-- Generated file — do not edit; regenerated with the SDK. -->

# InsightsV1Metric — operations

Accessor: `client.InsightsV1Metric` · Source: `src/TwilioSdk/Api/InsightsV1Metric.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListMetric

- **Server group**: `Default14`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListMetric(ListMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CallSid`
- **Query params (wire ← C#)**: `Edge` ← `Edge`, `Direction` ← `Direction`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListMetricResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListMetricRequest` | `src/TwilioSdk/Requests/InsightsV1Metric/ListMetricRequest.cs` |
| `MetricEnumTwilioEdge` | `src/TwilioSdk/Models/Enums/MetricEnumTwilioEdge.cs` |
| `MetricEnumStreamDirection` | `src/TwilioSdk/Models/Enums/MetricEnumStreamDirection.cs` |
| `ListMetricResponse` | `src/TwilioSdk/Models/ListMetricResponse.cs` |


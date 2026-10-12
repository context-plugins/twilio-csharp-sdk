<!-- Generated file — do not edit; regenerated with the SDK. -->

# InsightsV1CallApi — operations

Accessor: `client.InsightsV1CallApi` · Source: `src/TwilioSdk/Api/InsightsV1CallApi.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchCall2

- **Server group**: `Default14`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchCall2(FetchCall2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `InsightsV1Call`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchCall2Request` | `src/TwilioSdk/Requests/InsightsV1CallApi/FetchCall2Request.cs` |
| `InsightsV1Call` | `src/TwilioSdk/Models/InsightsV1Call.cs` |


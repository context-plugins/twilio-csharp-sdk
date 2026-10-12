<!-- Generated file — do not edit; regenerated with the SDK. -->

# InsightsV1Event — operations

Accessor: `client.InsightsV1Event` · Source: `src/TwilioSdk/Api/InsightsV1Event.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListEvent2

- **Server group**: `Default14`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListEvent2(ListEvent2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CallSid`
- **Query params (wire ← C#)**: `Edge` ← `Edge`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListEventResponse1`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListEvent2Request` | `src/TwilioSdk/Requests/InsightsV1Event/ListEvent2Request.cs` |
| `EventEnumTwilioEdge` | `src/TwilioSdk/Models/Enums/EventEnumTwilioEdge.cs` |
| `ListEventResponse1` | `src/TwilioSdk/Models/ListEventResponse1.cs` |


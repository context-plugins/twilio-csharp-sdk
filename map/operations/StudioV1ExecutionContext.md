<!-- Generated file — do not edit; regenerated with the SDK. -->

# StudioV1ExecutionContext — operations

Accessor: `client.StudioV1ExecutionContext` · Source: `src/TwilioSdk/Api/StudioV1ExecutionContext.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchExecutionContext

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchExecutionContext(FetchExecutionContextRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowSid`, `ExecutionSid`
- **Returns**: `StudioV1FlowExecutionExecutionContext`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchExecutionContextRequest` | `src/TwilioSdk/Requests/StudioV1ExecutionContext/FetchExecutionContextRequest.cs` |
| `StudioV1FlowExecutionExecutionContext` | `src/TwilioSdk/Models/StudioV1FlowExecutionExecutionContext.cs` |


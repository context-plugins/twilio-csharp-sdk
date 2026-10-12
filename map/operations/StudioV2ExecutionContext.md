<!-- Generated file — do not edit; regenerated with the SDK. -->

# StudioV2ExecutionContext — operations

Accessor: `client.StudioV2ExecutionContext` · Source: `src/TwilioSdk/Api/StudioV2ExecutionContext.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchExecutionContext2

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchExecutionContext2(FetchExecutionContext2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowSid`, `ExecutionSid`
- **Returns**: `StudioV1FlowExecutionExecutionContext`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchExecutionContext2Request` | `src/TwilioSdk/Requests/StudioV2ExecutionContext/FetchExecutionContext2Request.cs` |
| `StudioV1FlowExecutionExecutionContext` | `src/TwilioSdk/Models/StudioV1FlowExecutionExecutionContext.cs` |


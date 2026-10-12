<!-- Generated file — do not edit; regenerated with the SDK. -->

# StudioV1ExecutionStepContext — operations

Accessor: `client.StudioV1ExecutionStepContext` · Source: `src/TwilioSdk/Api/StudioV1ExecutionStepContext.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchExecutionStepContext

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchExecutionStepContext(FetchExecutionStepContextRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowSid`, `ExecutionSid`, `StepSid`
- **Returns**: `StudioV1FlowExecutionExecutionStepExecutionStepContext`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchExecutionStepContextRequest` | `src/TwilioSdk/Requests/StudioV1ExecutionStepContext/FetchExecutionStepContextRequest.cs` |
| `StudioV1FlowExecutionExecutionStepExecutionStepContext` | `src/TwilioSdk/Models/StudioV1FlowExecutionExecutionStepExecutionStepContext.cs` |


<!-- Generated file — do not edit; regenerated with the SDK. -->

# StudioV2ExecutionStepContext — operations

Accessor: `client.StudioV2ExecutionStepContext` · Source: `src/TwilioSdk/Api/StudioV2ExecutionStepContext.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchExecutionStepContext2

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchExecutionStepContext2(FetchExecutionStepContext2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowSid`, `ExecutionSid`, `StepSid`
- **Returns**: `StudioV1FlowExecutionExecutionStepExecutionStepContext`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchExecutionStepContext2Request` | `src/TwilioSdk/Requests/StudioV2ExecutionStepContext/FetchExecutionStepContext2Request.cs` |
| `StudioV1FlowExecutionExecutionStepExecutionStepContext` | `src/TwilioSdk/Models/StudioV1FlowExecutionExecutionStepExecutionStepContext.cs` |


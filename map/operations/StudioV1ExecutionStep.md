<!-- Generated file — do not edit; regenerated with the SDK. -->

# StudioV1ExecutionStep — operations

Accessor: `client.StudioV1ExecutionStep` · Source: `src/TwilioSdk/Api/StudioV1ExecutionStep.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchExecutionStep

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchExecutionStep(FetchExecutionStepRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowSid`, `ExecutionSid`, `Sid`
- **Returns**: `StudioV1FlowExecutionExecutionStep`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchExecutionStepRequest` | `src/TwilioSdk/Requests/StudioV1ExecutionStep/FetchExecutionStepRequest.cs` |
| `StudioV1FlowExecutionExecutionStep` | `src/TwilioSdk/Models/StudioV1FlowExecutionExecutionStep.cs` |

### ListExecutionStep

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListExecutionStep(ListExecutionStepRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowSid`, `ExecutionSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListExecutionStepResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListExecutionStepRequest` | `src/TwilioSdk/Requests/StudioV1ExecutionStep/ListExecutionStepRequest.cs` |
| `ListExecutionStepResponse` | `src/TwilioSdk/Models/ListExecutionStepResponse.cs` |


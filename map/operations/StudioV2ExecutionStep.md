<!-- Generated file — do not edit; regenerated with the SDK. -->

# StudioV2ExecutionStep — operations

Accessor: `client.StudioV2ExecutionStep` · Source: `src/TwilioSdk/Api/StudioV2ExecutionStep.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchExecutionStep2

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchExecutionStep2(FetchExecutionStep2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowSid`, `ExecutionSid`, `Sid`
- **Returns**: `StudioV1FlowExecutionExecutionStep`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchExecutionStep2Request` | `src/TwilioSdk/Requests/StudioV2ExecutionStep/FetchExecutionStep2Request.cs` |
| `StudioV1FlowExecutionExecutionStep` | `src/TwilioSdk/Models/StudioV1FlowExecutionExecutionStep.cs` |

### ListExecutionStep2

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListExecutionStep2(ListExecutionStep2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowSid`, `ExecutionSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListExecutionStepResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListExecutionStep2Request` | `src/TwilioSdk/Requests/StudioV2ExecutionStep/ListExecutionStep2Request.cs` |
| `ListExecutionStepResponse` | `src/TwilioSdk/Models/ListExecutionStepResponse.cs` |


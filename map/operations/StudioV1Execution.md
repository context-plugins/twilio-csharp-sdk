<!-- Generated file — do not edit; regenerated with the SDK. -->

# StudioV1Execution — operations

Accessor: `client.StudioV1Execution` · Source: `src/TwilioSdk/Api/StudioV1Execution.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateExecution

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateExecution(CreateExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowSid`, `To`, `From`
- **Returns**: `StudioV1FlowExecution`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateExecutionRequest` | `src/TwilioSdk/Requests/StudioV1Execution/CreateExecutionRequest.cs` |
| `StudioV1FlowExecution` | `src/TwilioSdk/Models/StudioV1FlowExecution.cs` |

### DeleteExecution

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteExecution(DeleteExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteExecutionRequest` | `src/TwilioSdk/Requests/StudioV1Execution/DeleteExecutionRequest.cs` |

### FetchExecution

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchExecution(FetchExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowSid`, `Sid`
- **Returns**: `StudioV1FlowExecution`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchExecutionRequest` | `src/TwilioSdk/Requests/StudioV1Execution/FetchExecutionRequest.cs` |
| `StudioV1FlowExecution` | `src/TwilioSdk/Models/StudioV1FlowExecution.cs` |

### ListExecution

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListExecution(ListExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowSid`
- **Query params (wire ← C#)**: `DateCreatedFrom` ← `DateCreatedFrom`, `DateCreatedTo` ← `DateCreatedTo`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListExecutionResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListExecutionRequest` | `src/TwilioSdk/Requests/StudioV1Execution/ListExecutionRequest.cs` |
| `ListExecutionResponse` | `src/TwilioSdk/Models/ListExecutionResponse.cs` |

### UpdateExecution

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateExecution(UpdateExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowSid`, `Sid`, `Status`
- **Returns**: `StudioV1FlowExecution`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateExecutionRequest` | `src/TwilioSdk/Requests/StudioV1Execution/UpdateExecutionRequest.cs` |
| `ExecutionEnumStatus` | `src/TwilioSdk/Models/Enums/ExecutionEnumStatus.cs` |
| `StudioV1FlowExecution` | `src/TwilioSdk/Models/StudioV1FlowExecution.cs` |


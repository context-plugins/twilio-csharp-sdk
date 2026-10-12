<!-- Generated file — do not edit; regenerated with the SDK. -->

# StudioV2Execution — operations

Accessor: `client.StudioV2Execution` · Source: `src/TwilioSdk/Api/StudioV2Execution.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateExecution2

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateExecution2(CreateExecution2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowSid`, `To`, `From`
- **Returns**: `StudioV2FlowExecution`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateExecution2Request` | `src/TwilioSdk/Requests/StudioV2Execution/CreateExecution2Request.cs` |
| `StudioV2FlowExecution` | `src/TwilioSdk/Models/StudioV2FlowExecution.cs` |

### DeleteExecution2

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteExecution2(DeleteExecution2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteExecution2Request` | `src/TwilioSdk/Requests/StudioV2Execution/DeleteExecution2Request.cs` |

### FetchExecution2

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchExecution2(FetchExecution2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowSid`, `Sid`
- **Returns**: `StudioV2FlowExecution`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchExecution2Request` | `src/TwilioSdk/Requests/StudioV2Execution/FetchExecution2Request.cs` |
| `StudioV2FlowExecution` | `src/TwilioSdk/Models/StudioV2FlowExecution.cs` |

### ListExecution2

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListExecution2(ListExecution2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowSid`
- **Query params (wire ← C#)**: `status` ← `Status`, `DateCreatedFrom` ← `DateCreatedFrom`, `DateCreatedTo` ← `DateCreatedTo`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListExecutionResponse1`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListExecution2Request` | `src/TwilioSdk/Requests/StudioV2Execution/ListExecution2Request.cs` |
| `EngagementEnumStatus` | `src/TwilioSdk/Models/Enums/EngagementEnumStatus.cs` |
| `ListExecutionResponse1` | `src/TwilioSdk/Models/ListExecutionResponse1.cs` |

### UpdateExecution2

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateExecution2(UpdateExecution2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowSid`, `Sid`, `Status`
- **Returns**: `StudioV2FlowExecution`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateExecution2Request` | `src/TwilioSdk/Requests/StudioV2Execution/UpdateExecution2Request.cs` |
| `EngagementEnumStatus` | `src/TwilioSdk/Models/Enums/EngagementEnumStatus.cs` |
| `StudioV2FlowExecution` | `src/TwilioSdk/Models/StudioV2FlowExecution.cs` |


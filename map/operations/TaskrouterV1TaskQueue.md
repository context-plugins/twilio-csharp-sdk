<!-- Generated file — do not edit; regenerated with the SDK. -->

# TaskrouterV1TaskQueue — operations

Accessor: `client.TaskrouterV1TaskQueue` · Source: `src/TwilioSdk/Api/TaskrouterV1TaskQueue.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTaskQueue

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateTaskQueue(CreateTaskQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `FriendlyName`
- **Returns**: `TaskrouterV1WorkspaceTaskQueue`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateTaskQueueRequest` | `src/TwilioSdk/Requests/TaskrouterV1TaskQueue/CreateTaskQueueRequest.cs` |
| `TaskQueueEnumTaskOrder` | `src/TwilioSdk/Models/Enums/TaskQueueEnumTaskOrder.cs` |
| `TaskrouterV1WorkspaceTaskQueue` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceTaskQueue.cs` |

### DeleteTaskQueue

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteTaskQueue(DeleteTaskQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteTaskQueueRequest` | `src/TwilioSdk/Requests/TaskrouterV1TaskQueue/DeleteTaskQueueRequest.cs` |

### FetchTaskQueue

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchTaskQueue(FetchTaskQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `Sid`
- **Returns**: `TaskrouterV1WorkspaceTaskQueue`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchTaskQueueRequest` | `src/TwilioSdk/Requests/TaskrouterV1TaskQueue/FetchTaskQueueRequest.cs` |
| `TaskrouterV1WorkspaceTaskQueue` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceTaskQueue.cs` |

### ListTaskQueue

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListTaskQueue(ListTaskQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`
- **Query params (wire ← C#)**: `FriendlyName` ← `FriendlyName`, `EvaluateWorkerAttributes` ← `EvaluateWorkerAttributes`, `WorkerSid` ← `WorkerSid`, `Ordering` ← `Ordering`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListTaskQueueResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListTaskQueueRequest` | `src/TwilioSdk/Requests/TaskrouterV1TaskQueue/ListTaskQueueRequest.cs` |
| `ListTaskQueueResponse` | `src/TwilioSdk/Models/ListTaskQueueResponse.cs` |

### UpdateTaskQueue

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateTaskQueue(UpdateTaskQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `Sid`
- **Returns**: `TaskrouterV1WorkspaceTaskQueue`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateTaskQueueRequest` | `src/TwilioSdk/Requests/TaskrouterV1TaskQueue/UpdateTaskQueueRequest.cs` |
| `TaskQueueEnumTaskOrder` | `src/TwilioSdk/Models/Enums/TaskQueueEnumTaskOrder.cs` |
| `TaskrouterV1WorkspaceTaskQueue` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceTaskQueue.cs` |


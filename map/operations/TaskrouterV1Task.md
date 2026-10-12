<!-- Generated file — do not edit; regenerated with the SDK. -->

# TaskrouterV1Task — operations

Accessor: `client.TaskrouterV1Task` · Source: `src/TwilioSdk/Api/TaskrouterV1Task.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTask

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateTask(CreateTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`
- **Returns**: `TaskrouterV1WorkspaceTask`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateTaskRequest` | `src/TwilioSdk/Requests/TaskrouterV1Task/CreateTaskRequest.cs` |
| `TaskrouterV1WorkspaceTask` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceTask.cs` |

### DeleteTask

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteTask(DeleteTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteTaskRequest` | `src/TwilioSdk/Requests/TaskrouterV1Task/DeleteTaskRequest.cs` |

### FetchTask

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchTask(FetchTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `Sid`
- **Returns**: `TaskrouterV1WorkspaceTask`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchTaskRequest` | `src/TwilioSdk/Requests/TaskrouterV1Task/FetchTaskRequest.cs` |
| `TaskrouterV1WorkspaceTask` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceTask.cs` |

### ListTask

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListTask(ListTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`
- **Query params (wire ← C#)**: `Priority` ← `Priority`, `AssignmentStatus` ← `AssignmentStatus`, `WorkflowSid` ← `WorkflowSid`, `WorkflowName` ← `WorkflowName`, `TaskQueueSid` ← `TaskQueueSid`, `TaskQueueName` ← `TaskQueueName`, `EvaluateTaskAttributes` ← `EvaluateTaskAttributes`, `RoutingTarget` ← `RoutingTarget`, `Ordering` ← `Ordering`, `HasAddons` ← `HasAddons`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListTaskResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListTaskRequest` | `src/TwilioSdk/Requests/TaskrouterV1Task/ListTaskRequest.cs` |
| `ListTaskResponse` | `src/TwilioSdk/Models/ListTaskResponse.cs` |

### UpdateTask

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateTask(UpdateTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `Sid`
- **Returns**: `TaskrouterV1WorkspaceTask`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateTaskRequest` | `src/TwilioSdk/Requests/TaskrouterV1Task/UpdateTaskRequest.cs` |
| `TaskEnumStatus` | `src/TwilioSdk/Models/Enums/TaskEnumStatus.cs` |
| `TaskrouterV1WorkspaceTask` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceTask.cs` |


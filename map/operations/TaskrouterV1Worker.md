<!-- Generated file — do not edit; regenerated with the SDK. -->

# TaskrouterV1Worker — operations

Accessor: `client.TaskrouterV1Worker` · Source: `src/TwilioSdk/Api/TaskrouterV1Worker.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateWorker

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateWorker(CreateWorkerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `FriendlyName`
- **Returns**: `TaskrouterV1WorkspaceWorker`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateWorkerRequest` | `src/TwilioSdk/Requests/TaskrouterV1Worker/CreateWorkerRequest.cs` |
| `TaskrouterV1WorkspaceWorker` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceWorker.cs` |

### DeleteWorker

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteWorker(DeleteWorkerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteWorkerRequest` | `src/TwilioSdk/Requests/TaskrouterV1Worker/DeleteWorkerRequest.cs` |

### FetchWorker

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchWorker(FetchWorkerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `Sid`
- **Returns**: `TaskrouterV1WorkspaceWorker`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchWorkerRequest` | `src/TwilioSdk/Requests/TaskrouterV1Worker/FetchWorkerRequest.cs` |
| `TaskrouterV1WorkspaceWorker` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceWorker.cs` |

### ListWorker

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListWorker(ListWorkerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`
- **Query params (wire ← C#)**: `ActivityName` ← `ActivityName`, `ActivitySid` ← `ActivitySid`, `Available` ← `Available`, `FriendlyName` ← `FriendlyName`, `TargetWorkersExpression` ← `TargetWorkersExpression`, `TaskQueueName` ← `TaskQueueName`, `TaskQueueSid` ← `TaskQueueSid`, `Ordering` ← `Ordering`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListWorkerResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListWorkerRequest` | `src/TwilioSdk/Requests/TaskrouterV1Worker/ListWorkerRequest.cs` |
| `ListWorkerResponse` | `src/TwilioSdk/Models/ListWorkerResponse.cs` |

### UpdateWorker

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateWorker(UpdateWorkerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `Sid`
- **Returns**: `TaskrouterV1WorkspaceWorker`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateWorkerRequest` | `src/TwilioSdk/Requests/TaskrouterV1Worker/UpdateWorkerRequest.cs` |
| `TaskrouterV1WorkspaceWorker` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceWorker.cs` |


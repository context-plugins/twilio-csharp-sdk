<!-- Generated file — do not edit; regenerated with the SDK. -->

# TaskrouterV1WorkspaceApi — operations

Accessor: `client.TaskrouterV1WorkspaceApi` · Source: `src/TwilioSdk/Api/TaskrouterV1WorkspaceApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateWorkspace

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateWorkspace(CreateWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FriendlyName`
- **Returns**: `TaskrouterV1Workspace`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateWorkspaceRequest` | `src/TwilioSdk/Requests/TaskrouterV1WorkspaceApi/CreateWorkspaceRequest.cs` |
| `WorkspaceEnumQueueOrder` | `src/TwilioSdk/Models/Enums/WorkspaceEnumQueueOrder.cs` |
| `TaskrouterV1Workspace` | `src/TwilioSdk/Models/TaskrouterV1Workspace.cs` |

### DeleteWorkspace

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteWorkspace(DeleteWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteWorkspaceRequest` | `src/TwilioSdk/Requests/TaskrouterV1WorkspaceApi/DeleteWorkspaceRequest.cs` |

### FetchWorkspace

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchWorkspace(FetchWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `TaskrouterV1Workspace`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchWorkspaceRequest` | `src/TwilioSdk/Requests/TaskrouterV1WorkspaceApi/FetchWorkspaceRequest.cs` |
| `TaskrouterV1Workspace` | `src/TwilioSdk/Models/TaskrouterV1Workspace.cs` |

### ListWorkspace

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListWorkspace(ListWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `FriendlyName` ← `FriendlyName`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListWorkspaceResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListWorkspaceRequest` | `src/TwilioSdk/Requests/TaskrouterV1WorkspaceApi/ListWorkspaceRequest.cs` |
| `ListWorkspaceResponse` | `src/TwilioSdk/Models/ListWorkspaceResponse.cs` |

### UpdateWorkspace

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateWorkspace(UpdateWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `TaskrouterV1Workspace`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateWorkspaceRequest` | `src/TwilioSdk/Requests/TaskrouterV1WorkspaceApi/UpdateWorkspaceRequest.cs` |
| `WorkspaceEnumQueueOrder` | `src/TwilioSdk/Models/Enums/WorkspaceEnumQueueOrder.cs` |
| `TaskrouterV1Workspace` | `src/TwilioSdk/Models/TaskrouterV1Workspace.cs` |


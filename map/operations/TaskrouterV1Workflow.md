<!-- Generated file — do not edit; regenerated with the SDK. -->

# TaskrouterV1Workflow — operations

Accessor: `client.TaskrouterV1Workflow` · Source: `src/TwilioSdk/Api/TaskrouterV1Workflow.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateWorkflow

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateWorkflow(CreateWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `FriendlyName`, `Configuration`
- **Returns**: `TaskrouterV1WorkspaceWorkflow`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateWorkflowRequest` | `src/TwilioSdk/Requests/TaskrouterV1Workflow/CreateWorkflowRequest.cs` |
| `TaskrouterV1WorkspaceWorkflow` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceWorkflow.cs` |

### DeleteWorkflow

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteWorkflow(DeleteWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteWorkflowRequest` | `src/TwilioSdk/Requests/TaskrouterV1Workflow/DeleteWorkflowRequest.cs` |

### FetchWorkflow

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchWorkflow(FetchWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `Sid`
- **Returns**: `TaskrouterV1WorkspaceWorkflow`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchWorkflowRequest` | `src/TwilioSdk/Requests/TaskrouterV1Workflow/FetchWorkflowRequest.cs` |
| `TaskrouterV1WorkspaceWorkflow` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceWorkflow.cs` |

### ListWorkflow

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListWorkflow(ListWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`
- **Query params (wire ← C#)**: `FriendlyName` ← `FriendlyName`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListWorkflowResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListWorkflowRequest` | `src/TwilioSdk/Requests/TaskrouterV1Workflow/ListWorkflowRequest.cs` |
| `ListWorkflowResponse` | `src/TwilioSdk/Models/ListWorkflowResponse.cs` |

### UpdateWorkflow

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateWorkflow(UpdateWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `Sid`
- **Returns**: `TaskrouterV1WorkspaceWorkflow`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateWorkflowRequest` | `src/TwilioSdk/Requests/TaskrouterV1Workflow/UpdateWorkflowRequest.cs` |
| `TaskrouterV1WorkspaceWorkflow` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceWorkflow.cs` |


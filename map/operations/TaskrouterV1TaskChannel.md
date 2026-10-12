<!-- Generated file — do not edit; regenerated with the SDK. -->

# TaskrouterV1TaskChannel — operations

Accessor: `client.TaskrouterV1TaskChannel` · Source: `src/TwilioSdk/Api/TaskrouterV1TaskChannel.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTaskChannel

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateTaskChannel(CreateTaskChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `FriendlyName`, `UniqueName`
- **Returns**: `TaskrouterV1WorkspaceTaskChannel`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateTaskChannelRequest` | `src/TwilioSdk/Requests/TaskrouterV1TaskChannel/CreateTaskChannelRequest.cs` |
| `TaskrouterV1WorkspaceTaskChannel` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceTaskChannel.cs` |

### DeleteTaskChannel

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteTaskChannel(DeleteTaskChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteTaskChannelRequest` | `src/TwilioSdk/Requests/TaskrouterV1TaskChannel/DeleteTaskChannelRequest.cs` |

### FetchTaskChannel

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchTaskChannel(FetchTaskChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `Sid`
- **Returns**: `TaskrouterV1WorkspaceTaskChannel`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchTaskChannelRequest` | `src/TwilioSdk/Requests/TaskrouterV1TaskChannel/FetchTaskChannelRequest.cs` |
| `TaskrouterV1WorkspaceTaskChannel` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceTaskChannel.cs` |

### ListTaskChannel

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListTaskChannel(ListTaskChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListTaskChannelResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListTaskChannelRequest` | `src/TwilioSdk/Requests/TaskrouterV1TaskChannel/ListTaskChannelRequest.cs` |
| `ListTaskChannelResponse` | `src/TwilioSdk/Models/ListTaskChannelResponse.cs` |

### UpdateTaskChannel

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateTaskChannel(UpdateTaskChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `Sid`
- **Returns**: `TaskrouterV1WorkspaceTaskChannel`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateTaskChannelRequest` | `src/TwilioSdk/Requests/TaskrouterV1TaskChannel/UpdateTaskChannelRequest.cs` |
| `TaskrouterV1WorkspaceTaskChannel` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceTaskChannel.cs` |


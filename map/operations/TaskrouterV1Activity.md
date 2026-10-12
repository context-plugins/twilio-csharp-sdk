<!-- Generated file — do not edit; regenerated with the SDK. -->

# TaskrouterV1Activity — operations

Accessor: `client.TaskrouterV1Activity` · Source: `src/TwilioSdk/Api/TaskrouterV1Activity.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateActivity

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateActivity(CreateActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `FriendlyName`
- **Returns**: `TaskrouterV1WorkspaceActivity`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateActivityRequest` | `src/TwilioSdk/Requests/TaskrouterV1Activity/CreateActivityRequest.cs` |
| `TaskrouterV1WorkspaceActivity` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceActivity.cs` |

### DeleteActivity

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteActivity(DeleteActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteActivityRequest` | `src/TwilioSdk/Requests/TaskrouterV1Activity/DeleteActivityRequest.cs` |

### FetchActivity

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchActivity(FetchActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `Sid`
- **Returns**: `TaskrouterV1WorkspaceActivity`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchActivityRequest` | `src/TwilioSdk/Requests/TaskrouterV1Activity/FetchActivityRequest.cs` |
| `TaskrouterV1WorkspaceActivity` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceActivity.cs` |

### ListActivity

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListActivity(ListActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`
- **Query params (wire ← C#)**: `FriendlyName` ← `FriendlyName`, `Available` ← `Available`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListActivityResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListActivityRequest` | `src/TwilioSdk/Requests/TaskrouterV1Activity/ListActivityRequest.cs` |
| `ListActivityResponse` | `src/TwilioSdk/Models/ListActivityResponse.cs` |

### UpdateActivity

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateActivity(UpdateActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `Sid`
- **Returns**: `TaskrouterV1WorkspaceActivity`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateActivityRequest` | `src/TwilioSdk/Requests/TaskrouterV1Activity/UpdateActivityRequest.cs` |
| `TaskrouterV1WorkspaceActivity` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceActivity.cs` |


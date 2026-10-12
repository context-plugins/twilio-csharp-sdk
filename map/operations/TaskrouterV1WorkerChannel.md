<!-- Generated file — do not edit; regenerated with the SDK. -->

# TaskrouterV1WorkerChannel — operations

Accessor: `client.TaskrouterV1WorkerChannel` · Source: `src/TwilioSdk/Api/TaskrouterV1WorkerChannel.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchWorkerChannel

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchWorkerChannel(FetchWorkerChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `WorkerSid`, `Sid`
- **Returns**: `TaskrouterV1WorkspaceWorkerWorkerChannel`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchWorkerChannelRequest` | `src/TwilioSdk/Requests/TaskrouterV1WorkerChannel/FetchWorkerChannelRequest.cs` |
| `TaskrouterV1WorkspaceWorkerWorkerChannel` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceWorkerWorkerChannel.cs` |

### ListWorkerChannel

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListWorkerChannel(ListWorkerChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `WorkerSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListWorkerChannelResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListWorkerChannelRequest` | `src/TwilioSdk/Requests/TaskrouterV1WorkerChannel/ListWorkerChannelRequest.cs` |
| `ListWorkerChannelResponse` | `src/TwilioSdk/Models/ListWorkerChannelResponse.cs` |

### UpdateWorkerChannel

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateWorkerChannel(UpdateWorkerChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `WorkerSid`, `Sid`
- **Returns**: `TaskrouterV1WorkspaceWorkerWorkerChannel`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateWorkerChannelRequest` | `src/TwilioSdk/Requests/TaskrouterV1WorkerChannel/UpdateWorkerChannelRequest.cs` |
| `TaskrouterV1WorkspaceWorkerWorkerChannel` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceWorkerWorkerChannel.cs` |


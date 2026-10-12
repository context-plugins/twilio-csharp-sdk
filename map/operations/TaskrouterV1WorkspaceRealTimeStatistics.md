<!-- Generated file — do not edit; regenerated with the SDK. -->

# TaskrouterV1WorkspaceRealTimeStatistics — operations

Accessor: `client.TaskrouterV1WorkspaceRealTimeStatistics` · Source: `src/TwilioSdk/Api/TaskrouterV1WorkspaceRealTimeStatistics.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchWorkspaceRealTimeStatistics

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchWorkspaceRealTimeStatistics(FetchWorkspaceRealTimeStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`
- **Query params (wire ← C#)**: `TaskChannel` ← `TaskChannel`
- **Returns**: `TaskrouterV1WorkspaceWorkspaceRealTimeStatistics`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchWorkspaceRealTimeStatisticsRequest` | `src/TwilioSdk/Requests/TaskrouterV1WorkspaceRealTimeStatistics/FetchWorkspaceRealTimeStatisticsRequest.cs` |
| `TaskrouterV1WorkspaceWorkspaceRealTimeStatistics` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceWorkspaceRealTimeStatistics.cs` |


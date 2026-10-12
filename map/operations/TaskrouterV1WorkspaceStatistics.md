<!-- Generated file — do not edit; regenerated with the SDK. -->

# TaskrouterV1WorkspaceStatistics — operations

Accessor: `client.TaskrouterV1WorkspaceStatistics` · Source: `src/TwilioSdk/Api/TaskrouterV1WorkspaceStatistics.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchWorkspaceStatistics

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchWorkspaceStatistics(FetchWorkspaceStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`
- **Query params (wire ← C#)**: `Minutes` ← `Minutes`, `StartDate` ← `StartDate`, `EndDate` ← `EndDate`, `TaskChannel` ← `TaskChannel`, `SplitByWaitTime` ← `SplitByWaitTime`
- **Returns**: `TaskrouterV1WorkspaceWorkspaceStatistics`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchWorkspaceStatisticsRequest` | `src/TwilioSdk/Requests/TaskrouterV1WorkspaceStatistics/FetchWorkspaceStatisticsRequest.cs` |
| `TaskrouterV1WorkspaceWorkspaceStatistics` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceWorkspaceStatistics.cs` |


<!-- Generated file — do not edit; regenerated with the SDK. -->

# TaskrouterV1WorkspaceCumulativeStatistics — operations

Accessor: `client.TaskrouterV1WorkspaceCumulativeStatistics` · Source: `src/TwilioSdk/Api/TaskrouterV1WorkspaceCumulativeStatistics.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchWorkspaceCumulativeStatistics

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchWorkspaceCumulativeStatistics(FetchWorkspaceCumulativeStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`
- **Query params (wire ← C#)**: `EndDate` ← `EndDate`, `Minutes` ← `Minutes`, `StartDate` ← `StartDate`, `TaskChannel` ← `TaskChannel`, `SplitByWaitTime` ← `SplitByWaitTime`
- **Returns**: `TaskrouterV1WorkspaceWorkspaceCumulativeStatistics`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchWorkspaceCumulativeStatisticsRequest` | `src/TwilioSdk/Requests/TaskrouterV1WorkspaceCumulativeStatistics/FetchWorkspaceCumulativeStatisticsRequest.cs` |
| `TaskrouterV1WorkspaceWorkspaceCumulativeStatistics` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceWorkspaceCumulativeStatistics.cs` |


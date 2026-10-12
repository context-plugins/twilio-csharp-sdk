<!-- Generated file — do not edit; regenerated with the SDK. -->

# TaskrouterV1TaskQueueCumulativeStatistics — operations

Accessor: `client.TaskrouterV1TaskQueueCumulativeStatistics` · Source: `src/TwilioSdk/Api/TaskrouterV1TaskQueueCumulativeStatistics.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchTaskQueueCumulativeStatistics

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchTaskQueueCumulativeStatistics(FetchTaskQueueCumulativeStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `TaskQueueSid`
- **Query params (wire ← C#)**: `EndDate` ← `EndDate`, `Minutes` ← `Minutes`, `StartDate` ← `StartDate`, `TaskChannel` ← `TaskChannel`, `SplitByWaitTime` ← `SplitByWaitTime`
- **Returns**: `TaskrouterV1WorkspaceTaskQueueTaskQueueCumulativeStatistics`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchTaskQueueCumulativeStatisticsRequest` | `src/TwilioSdk/Requests/TaskrouterV1TaskQueueCumulativeStatistics/FetchTaskQueueCumulativeStatisticsRequest.cs` |
| `TaskrouterV1WorkspaceTaskQueueTaskQueueCumulativeStatistics` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceTaskQueueTaskQueueCumulativeStatistics.cs` |


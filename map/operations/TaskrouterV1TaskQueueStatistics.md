<!-- Generated file — do not edit; regenerated with the SDK. -->

# TaskrouterV1TaskQueueStatistics — operations

Accessor: `client.TaskrouterV1TaskQueueStatistics` · Source: `src/TwilioSdk/Api/TaskrouterV1TaskQueueStatistics.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchTaskQueueStatistics

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchTaskQueueStatistics(FetchTaskQueueStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `TaskQueueSid`
- **Query params (wire ← C#)**: `EndDate` ← `EndDate`, `Minutes` ← `Minutes`, `StartDate` ← `StartDate`, `TaskChannel` ← `TaskChannel`, `SplitByWaitTime` ← `SplitByWaitTime`
- **Returns**: `TaskrouterV1WorkspaceTaskQueueTaskQueueStatistics`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchTaskQueueStatisticsRequest` | `src/TwilioSdk/Requests/TaskrouterV1TaskQueueStatistics/FetchTaskQueueStatisticsRequest.cs` |
| `TaskrouterV1WorkspaceTaskQueueTaskQueueStatistics` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceTaskQueueTaskQueueStatistics.cs` |


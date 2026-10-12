<!-- Generated file — do not edit; regenerated with the SDK. -->

# TaskrouterV1TaskQueueRealTimeStatistics — operations

Accessor: `client.TaskrouterV1TaskQueueRealTimeStatistics` · Source: `src/TwilioSdk/Api/TaskrouterV1TaskQueueRealTimeStatistics.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchTaskQueueRealTimeStatistics

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchTaskQueueRealTimeStatistics(FetchTaskQueueRealTimeStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `TaskQueueSid`
- **Query params (wire ← C#)**: `TaskChannel` ← `TaskChannel`
- **Returns**: `TaskrouterV1WorkspaceTaskQueueTaskQueueRealTimeStatistics`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchTaskQueueRealTimeStatisticsRequest` | `src/TwilioSdk/Requests/TaskrouterV1TaskQueueRealTimeStatistics/FetchTaskQueueRealTimeStatisticsRequest.cs` |
| `TaskrouterV1WorkspaceTaskQueueTaskQueueRealTimeStatistics` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceTaskQueueTaskQueueRealTimeStatistics.cs` |


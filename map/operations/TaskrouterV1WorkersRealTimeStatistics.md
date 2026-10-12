<!-- Generated file — do not edit; regenerated with the SDK. -->

# TaskrouterV1WorkersRealTimeStatistics — operations

Accessor: `client.TaskrouterV1WorkersRealTimeStatistics` · Source: `src/TwilioSdk/Api/TaskrouterV1WorkersRealTimeStatistics.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchWorkersRealTimeStatistics

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchWorkersRealTimeStatistics(FetchWorkersRealTimeStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`
- **Query params (wire ← C#)**: `TaskChannel` ← `TaskChannel`
- **Returns**: `TaskrouterV1WorkspaceWorkerWorkersRealTimeStatistics`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchWorkersRealTimeStatisticsRequest` | `src/TwilioSdk/Requests/TaskrouterV1WorkersRealTimeStatistics/FetchWorkersRealTimeStatisticsRequest.cs` |
| `TaskrouterV1WorkspaceWorkerWorkersRealTimeStatistics` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceWorkerWorkersRealTimeStatistics.cs` |


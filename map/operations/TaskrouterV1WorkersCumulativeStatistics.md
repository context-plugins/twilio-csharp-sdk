<!-- Generated file — do not edit; regenerated with the SDK. -->

# TaskrouterV1WorkersCumulativeStatistics — operations

Accessor: `client.TaskrouterV1WorkersCumulativeStatistics` · Source: `src/TwilioSdk/Api/TaskrouterV1WorkersCumulativeStatistics.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchWorkersCumulativeStatistics

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchWorkersCumulativeStatistics(FetchWorkersCumulativeStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`
- **Query params (wire ← C#)**: `EndDate` ← `EndDate`, `Minutes` ← `Minutes`, `StartDate` ← `StartDate`, `TaskChannel` ← `TaskChannel`
- **Returns**: `TaskrouterV1WorkspaceWorkerWorkersCumulativeStatistics`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchWorkersCumulativeStatisticsRequest` | `src/TwilioSdk/Requests/TaskrouterV1WorkersCumulativeStatistics/FetchWorkersCumulativeStatisticsRequest.cs` |
| `TaskrouterV1WorkspaceWorkerWorkersCumulativeStatistics` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceWorkerWorkersCumulativeStatistics.cs` |


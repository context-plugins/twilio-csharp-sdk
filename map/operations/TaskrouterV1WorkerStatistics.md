<!-- Generated file — do not edit; regenerated with the SDK. -->

# TaskrouterV1WorkerStatistics — operations

Accessor: `client.TaskrouterV1WorkerStatistics` · Source: `src/TwilioSdk/Api/TaskrouterV1WorkerStatistics.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchWorkerInstanceStatistics

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchWorkerInstanceStatistics(FetchWorkerInstanceStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `WorkerSid`
- **Query params (wire ← C#)**: `Minutes` ← `Minutes`, `StartDate` ← `StartDate`, `EndDate` ← `EndDate`, `TaskChannel` ← `TaskChannel`
- **Returns**: `TaskrouterV1WorkspaceWorkerWorkerInstanceStatistics`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchWorkerInstanceStatisticsRequest` | `src/TwilioSdk/Requests/TaskrouterV1WorkerStatistics/FetchWorkerInstanceStatisticsRequest.cs` |
| `TaskrouterV1WorkspaceWorkerWorkerInstanceStatistics` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceWorkerWorkerInstanceStatistics.cs` |


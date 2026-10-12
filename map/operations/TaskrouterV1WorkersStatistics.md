<!-- Generated file — do not edit; regenerated with the SDK. -->

# TaskrouterV1WorkersStatistics — operations

Accessor: `client.TaskrouterV1WorkersStatistics` · Source: `src/TwilioSdk/Api/TaskrouterV1WorkersStatistics.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchWorkerStatistics

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchWorkerStatistics(FetchWorkerStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`
- **Query params (wire ← C#)**: `Minutes` ← `Minutes`, `StartDate` ← `StartDate`, `EndDate` ← `EndDate`, `TaskQueueSid` ← `TaskQueueSid`, `TaskQueueName` ← `TaskQueueName`, `FriendlyName` ← `FriendlyName`, `TaskChannel` ← `TaskChannel`
- **Returns**: `TaskrouterV1WorkspaceWorkerWorkerStatistics`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchWorkerStatisticsRequest` | `src/TwilioSdk/Requests/TaskrouterV1WorkersStatistics/FetchWorkerStatisticsRequest.cs` |
| `TaskrouterV1WorkspaceWorkerWorkerStatistics` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceWorkerWorkerStatistics.cs` |


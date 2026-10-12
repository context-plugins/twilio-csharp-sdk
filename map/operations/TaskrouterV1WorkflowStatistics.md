<!-- Generated file — do not edit; regenerated with the SDK. -->

# TaskrouterV1WorkflowStatistics — operations

Accessor: `client.TaskrouterV1WorkflowStatistics` · Source: `src/TwilioSdk/Api/TaskrouterV1WorkflowStatistics.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchWorkflowStatistics

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchWorkflowStatistics(FetchWorkflowStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `WorkflowSid`
- **Query params (wire ← C#)**: `Minutes` ← `Minutes`, `StartDate` ← `StartDate`, `EndDate` ← `EndDate`, `TaskChannel` ← `TaskChannel`, `SplitByWaitTime` ← `SplitByWaitTime`
- **Returns**: `TaskrouterV1WorkspaceWorkflowWorkflowStatistics`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchWorkflowStatisticsRequest` | `src/TwilioSdk/Requests/TaskrouterV1WorkflowStatistics/FetchWorkflowStatisticsRequest.cs` |
| `TaskrouterV1WorkspaceWorkflowWorkflowStatistics` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceWorkflowWorkflowStatistics.cs` |


<!-- Generated file — do not edit; regenerated with the SDK. -->

# TaskrouterV1WorkflowCumulativeStatistics — operations

Accessor: `client.TaskrouterV1WorkflowCumulativeStatistics` · Source: `src/TwilioSdk/Api/TaskrouterV1WorkflowCumulativeStatistics.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchWorkflowCumulativeStatistics

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchWorkflowCumulativeStatistics(FetchWorkflowCumulativeStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `WorkflowSid`
- **Query params (wire ← C#)**: `EndDate` ← `EndDate`, `Minutes` ← `Minutes`, `StartDate` ← `StartDate`, `TaskChannel` ← `TaskChannel`, `SplitByWaitTime` ← `SplitByWaitTime`
- **Returns**: `TaskrouterV1WorkspaceWorkflowWorkflowCumulativeStatistics`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchWorkflowCumulativeStatisticsRequest` | `src/TwilioSdk/Requests/TaskrouterV1WorkflowCumulativeStatistics/FetchWorkflowCumulativeStatisticsRequest.cs` |
| `TaskrouterV1WorkspaceWorkflowWorkflowCumulativeStatistics` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceWorkflowWorkflowCumulativeStatistics.cs` |


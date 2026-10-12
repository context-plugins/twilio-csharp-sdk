<!-- Generated file — do not edit; regenerated with the SDK. -->

# TaskrouterV1WorkflowRealTimeStatistics — operations

Accessor: `client.TaskrouterV1WorkflowRealTimeStatistics` · Source: `src/TwilioSdk/Api/TaskrouterV1WorkflowRealTimeStatistics.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchWorkflowRealTimeStatistics

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchWorkflowRealTimeStatistics(FetchWorkflowRealTimeStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `WorkflowSid`
- **Query params (wire ← C#)**: `TaskChannel` ← `TaskChannel`
- **Returns**: `TaskrouterV1WorkspaceWorkflowWorkflowRealTimeStatistics`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchWorkflowRealTimeStatisticsRequest` | `src/TwilioSdk/Requests/TaskrouterV1WorkflowRealTimeStatistics/FetchWorkflowRealTimeStatisticsRequest.cs` |
| `TaskrouterV1WorkspaceWorkflowWorkflowRealTimeStatistics` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceWorkflowWorkflowRealTimeStatistics.cs` |


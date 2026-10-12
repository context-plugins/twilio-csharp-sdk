<!-- Generated file — do not edit; regenerated with the SDK. -->

# TaskrouterV1TaskQueuesStatistics — operations

Accessor: `client.TaskrouterV1TaskQueuesStatistics` · Source: `src/TwilioSdk/Api/TaskrouterV1TaskQueuesStatistics.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListTaskQueuesStatistics

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListTaskQueuesStatistics(ListTaskQueuesStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`
- **Query params (wire ← C#)**: `EndDate` ← `EndDate`, `FriendlyName` ← `FriendlyName`, `Minutes` ← `Minutes`, `StartDate` ← `StartDate`, `TaskChannel` ← `TaskChannel`, `SplitByWaitTime` ← `SplitByWaitTime`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListTaskQueuesStatisticsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListTaskQueuesStatisticsRequest` | `src/TwilioSdk/Requests/TaskrouterV1TaskQueuesStatistics/ListTaskQueuesStatisticsRequest.cs` |
| `ListTaskQueuesStatisticsResponse` | `src/TwilioSdk/Models/ListTaskQueuesStatisticsResponse.cs` |


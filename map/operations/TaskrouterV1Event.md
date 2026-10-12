<!-- Generated file — do not edit; regenerated with the SDK. -->

# TaskrouterV1Event — operations

Accessor: `client.TaskrouterV1Event` · Source: `src/TwilioSdk/Api/TaskrouterV1Event.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchEvent

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchEvent(FetchEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `Sid`
- **Returns**: `TaskrouterV1WorkspaceEvent`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchEventRequest` | `src/TwilioSdk/Requests/TaskrouterV1Event/FetchEventRequest.cs` |
| `TaskrouterV1WorkspaceEvent` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceEvent.cs` |

### ListEvent

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListEvent(ListEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`
- **Query params (wire ← C#)**: `EndDate` ← `EndDate`, `EventType` ← `EventType`, `Minutes` ← `Minutes`, `ReservationSid` ← `ReservationSid`, `StartDate` ← `StartDate`, `TaskQueueSid` ← `TaskQueueSid`, `TaskSid` ← `TaskSid`, `WorkerSid` ← `WorkerSid`, `WorkflowSid` ← `WorkflowSid`, `TaskChannel` ← `TaskChannel`, `Sid` ← `Sid`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListEventResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListEventRequest` | `src/TwilioSdk/Requests/TaskrouterV1Event/ListEventRequest.cs` |
| `ListEventResponse` | `src/TwilioSdk/Models/ListEventResponse.cs` |


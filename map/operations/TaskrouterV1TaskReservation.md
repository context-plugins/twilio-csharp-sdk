<!-- Generated file — do not edit; regenerated with the SDK. -->

# TaskrouterV1TaskReservation — operations

Accessor: `client.TaskrouterV1TaskReservation` · Source: `src/TwilioSdk/Api/TaskrouterV1TaskReservation.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchTaskReservation

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchTaskReservation(FetchTaskReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `TaskSid`, `Sid`
- **Returns**: `TaskrouterV1WorkspaceTaskTaskReservation`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchTaskReservationRequest` | `src/TwilioSdk/Requests/TaskrouterV1TaskReservation/FetchTaskReservationRequest.cs` |
| `TaskrouterV1WorkspaceTaskTaskReservation` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceTaskTaskReservation.cs` |

### ListTaskReservation

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListTaskReservation(ListTaskReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `TaskSid`
- **Query params (wire ← C#)**: `ReservationStatus` ← `ReservationStatus`, `WorkerSid` ← `WorkerSid`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListTaskReservationResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListTaskReservationRequest` | `src/TwilioSdk/Requests/TaskrouterV1TaskReservation/ListTaskReservationRequest.cs` |
| `TaskReservationEnumStatus` | `src/TwilioSdk/Models/Enums/TaskReservationEnumStatus.cs` |
| `ListTaskReservationResponse` | `src/TwilioSdk/Models/ListTaskReservationResponse.cs` |

### UpdateTaskReservation

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateTaskReservation(UpdateTaskReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `TaskSid`, `Sid`
- **Returns**: `TaskrouterV1WorkspaceTaskTaskReservation`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateTaskReservationRequest` | `src/TwilioSdk/Requests/TaskrouterV1TaskReservation/UpdateTaskReservationRequest.cs` |
| `TaskReservationEnumStatus` | `src/TwilioSdk/Models/Enums/TaskReservationEnumStatus.cs` |
| `AmdStatusCallbackMethod` | `src/TwilioSdk/Models/Enums/AmdStatusCallbackMethod.cs` |
| `CallEnumEvent` | `src/TwilioSdk/Models/Enums/CallEnumEvent.cs` |
| `TaskReservationEnumConferenceEvent` | `src/TwilioSdk/Models/Enums/TaskReservationEnumConferenceEvent.cs` |
| `TaskReservationEnumSupervisorMode` | `src/TwilioSdk/Models/Enums/TaskReservationEnumSupervisorMode.cs` |
| `TaskrouterV1WorkspaceTaskTaskReservation` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceTaskTaskReservation.cs` |


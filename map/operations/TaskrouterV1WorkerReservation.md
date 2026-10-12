<!-- Generated file — do not edit; regenerated with the SDK. -->

# TaskrouterV1WorkerReservation — operations

Accessor: `client.TaskrouterV1WorkerReservation` · Source: `src/TwilioSdk/Api/TaskrouterV1WorkerReservation.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchWorkerReservation

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchWorkerReservation(FetchWorkerReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `WorkerSid`, `Sid`
- **Returns**: `TaskrouterV1WorkspaceWorkerWorkerReservation`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchWorkerReservationRequest` | `src/TwilioSdk/Requests/TaskrouterV1WorkerReservation/FetchWorkerReservationRequest.cs` |
| `TaskrouterV1WorkspaceWorkerWorkerReservation` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceWorkerWorkerReservation.cs` |

### ListWorkerReservation

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListWorkerReservation(ListWorkerReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `WorkerSid`
- **Query params (wire ← C#)**: `ReservationStatus` ← `ReservationStatus`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListWorkerReservationResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListWorkerReservationRequest` | `src/TwilioSdk/Requests/TaskrouterV1WorkerReservation/ListWorkerReservationRequest.cs` |
| `WorkerReservationEnumStatus` | `src/TwilioSdk/Models/Enums/WorkerReservationEnumStatus.cs` |
| `ListWorkerReservationResponse` | `src/TwilioSdk/Models/ListWorkerReservationResponse.cs` |

### UpdateWorkerReservation

- **Server group**: `Default8`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateWorkerReservation(UpdateWorkerReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceSid`, `WorkerSid`, `Sid`
- **Returns**: `TaskrouterV1WorkspaceWorkerWorkerReservation`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateWorkerReservationRequest` | `src/TwilioSdk/Requests/TaskrouterV1WorkerReservation/UpdateWorkerReservationRequest.cs` |
| `WorkerReservationEnumStatus` | `src/TwilioSdk/Models/Enums/WorkerReservationEnumStatus.cs` |
| `AmdStatusCallbackMethod` | `src/TwilioSdk/Models/Enums/AmdStatusCallbackMethod.cs` |
| `CallEnumEvent` | `src/TwilioSdk/Models/Enums/CallEnumEvent.cs` |
| `WorkerReservationEnumConferenceEvent` | `src/TwilioSdk/Models/Enums/WorkerReservationEnumConferenceEvent.cs` |
| `TaskrouterV1WorkspaceWorkerWorkerReservation` | `src/TwilioSdk/Models/TaskrouterV1WorkspaceWorkerWorkerReservation.cs` |


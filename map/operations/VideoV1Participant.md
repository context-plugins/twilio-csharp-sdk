<!-- Generated file — do not edit; regenerated with the SDK. -->

# VideoV1Participant — operations

Accessor: `client.VideoV1Participant` · Source: `src/TwilioSdk/Api/VideoV1Participant.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchRoomParticipant

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchRoomParticipant(FetchRoomParticipantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoomSid`, `Sid`
- **Returns**: `VideoV1RoomRoomParticipant`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchRoomParticipantRequest` | `src/TwilioSdk/Requests/VideoV1Participant/FetchRoomParticipantRequest.cs` |
| `VideoV1RoomRoomParticipant` | `src/TwilioSdk/Models/VideoV1RoomRoomParticipant.cs` |

### ListRoomParticipant

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListRoomParticipant(ListRoomParticipantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoomSid`
- **Query params (wire ← C#)**: `Status` ← `Status`, `Identity` ← `Identity`, `DateCreatedAfter` ← `DateCreatedAfter`, `DateCreatedBefore` ← `DateCreatedBefore`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListRoomParticipantResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListRoomParticipantRequest` | `src/TwilioSdk/Requests/VideoV1Participant/ListRoomParticipantRequest.cs` |
| `RoomParticipantEnumStatus` | `src/TwilioSdk/Models/Enums/RoomParticipantEnumStatus.cs` |
| `ListRoomParticipantResponse` | `src/TwilioSdk/Models/ListRoomParticipantResponse.cs` |

### UpdateRoomParticipant

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateRoomParticipant(UpdateRoomParticipantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoomSid`, `Sid`
- **Returns**: `VideoV1RoomRoomParticipant`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateRoomParticipantRequest` | `src/TwilioSdk/Requests/VideoV1Participant/UpdateRoomParticipantRequest.cs` |
| `RoomParticipantEnumStatus` | `src/TwilioSdk/Models/Enums/RoomParticipantEnumStatus.cs` |
| `VideoV1RoomRoomParticipant` | `src/TwilioSdk/Models/VideoV1RoomRoomParticipant.cs` |


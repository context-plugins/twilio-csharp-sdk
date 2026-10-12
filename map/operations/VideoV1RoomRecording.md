<!-- Generated file — do not edit; regenerated with the SDK. -->

# VideoV1RoomRecording — operations

Accessor: `client.VideoV1RoomRecording` · Source: `src/TwilioSdk/Api/VideoV1RoomRecording.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteRoomRecording

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteRoomRecording(DeleteRoomRecordingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoomSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteRoomRecordingRequest` | `src/TwilioSdk/Requests/VideoV1RoomRecording/DeleteRoomRecordingRequest.cs` |

### FetchRoomRecording

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchRoomRecording(FetchRoomRecordingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoomSid`, `Sid`
- **Returns**: `VideoV1RoomRoomRecording`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchRoomRecordingRequest` | `src/TwilioSdk/Requests/VideoV1RoomRecording/FetchRoomRecordingRequest.cs` |
| `VideoV1RoomRoomRecording` | `src/TwilioSdk/Models/VideoV1RoomRoomRecording.cs` |

### ListRoomRecording

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListRoomRecording(ListRoomRecordingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoomSid`
- **Query params (wire ← C#)**: `Status` ← `Status`, `SourceSid` ← `SourceSid`, `DateCreatedAfter` ← `DateCreatedAfter`, `DateCreatedBefore` ← `DateCreatedBefore`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListRoomRecordingResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListRoomRecordingRequest` | `src/TwilioSdk/Requests/VideoV1RoomRecording/ListRoomRecordingRequest.cs` |
| `RoomRecordingEnumStatus` | `src/TwilioSdk/Models/Enums/RoomRecordingEnumStatus.cs` |
| `ListRoomRecordingResponse` | `src/TwilioSdk/Models/ListRoomRecordingResponse.cs` |


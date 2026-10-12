<!-- Generated file — do not edit; regenerated with the SDK. -->

# VideoV1RoomApi — operations

Accessor: `client.VideoV1RoomApi` · Source: `src/TwilioSdk/Api/VideoV1RoomApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateRoom

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateRoom(CreateRoomRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `VideoV1Room`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateRoomRequest` | `src/TwilioSdk/Requests/VideoV1RoomApi/CreateRoomRequest.cs` |
| `RoomEnumRoomType` | `src/TwilioSdk/Models/Enums/RoomEnumRoomType.cs` |
| `AmdStatusCallbackMethod` | `src/TwilioSdk/Models/Enums/AmdStatusCallbackMethod.cs` |
| `RoomEnumVideoCodec` | `src/TwilioSdk/Models/Enums/RoomEnumVideoCodec.cs` |
| `VideoV1Room` | `src/TwilioSdk/Models/VideoV1Room.cs` |

### FetchRoom

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchRoom(FetchRoomRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `VideoV1Room`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchRoomRequest` | `src/TwilioSdk/Requests/VideoV1RoomApi/FetchRoomRequest.cs` |
| `VideoV1Room` | `src/TwilioSdk/Models/VideoV1Room.cs` |

### ListRoom

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListRoom(ListRoomRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `Status` ← `Status`, `UniqueName` ← `UniqueName`, `DateCreatedAfter` ← `DateCreatedAfter`, `DateCreatedBefore` ← `DateCreatedBefore`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListRoomResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListRoomRequest` | `src/TwilioSdk/Requests/VideoV1RoomApi/ListRoomRequest.cs` |
| `RecordingTranscriptionEnumStatus` | `src/TwilioSdk/Models/Enums/RecordingTranscriptionEnumStatus.cs` |
| `ListRoomResponse` | `src/TwilioSdk/Models/ListRoomResponse.cs` |

### UpdateRoom

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateRoom(UpdateRoomRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`, `Status`
- **Returns**: `VideoV1Room`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateRoomRequest` | `src/TwilioSdk/Requests/VideoV1RoomApi/UpdateRoomRequest.cs` |
| `RecordingTranscriptionEnumStatus` | `src/TwilioSdk/Models/Enums/RecordingTranscriptionEnumStatus.cs` |
| `VideoV1Room` | `src/TwilioSdk/Models/VideoV1Room.cs` |


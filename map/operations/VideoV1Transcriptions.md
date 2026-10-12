<!-- Generated file — do not edit; regenerated with the SDK. -->

# VideoV1Transcriptions — operations

Accessor: `client.VideoV1Transcriptions` · Source: `src/TwilioSdk/Api/VideoV1Transcriptions.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateRoomTranscriptions

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateRoomTranscriptions(CreateRoomTranscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoomSid`
- **Returns**: `VideoV1RoomRoomTranscriptions`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateRoomTranscriptionsRequest` | `src/TwilioSdk/Requests/VideoV1Transcriptions/CreateRoomTranscriptionsRequest.cs` |
| `VideoV1RoomRoomTranscriptions` | `src/TwilioSdk/Models/VideoV1RoomRoomTranscriptions.cs` |

### FetchRoomTranscriptions

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchRoomTranscriptions(FetchRoomTranscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoomSid`, `Ttid`
- **Returns**: `VideoV1RoomRoomTranscriptions`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchRoomTranscriptionsRequest` | `src/TwilioSdk/Requests/VideoV1Transcriptions/FetchRoomTranscriptionsRequest.cs` |
| `VideoV1RoomRoomTranscriptions` | `src/TwilioSdk/Models/VideoV1RoomRoomTranscriptions.cs` |

### ListRoomTranscriptions

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListRoomTranscriptions(ListRoomTranscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoomSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListRoomTranscriptionsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListRoomTranscriptionsRequest` | `src/TwilioSdk/Requests/VideoV1Transcriptions/ListRoomTranscriptionsRequest.cs` |
| `ListRoomTranscriptionsResponse` | `src/TwilioSdk/Models/ListRoomTranscriptionsResponse.cs` |

### UpdateRoomTranscriptions

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateRoomTranscriptions(UpdateRoomTranscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoomSid`, `Ttid`
- **Returns**: `VideoV1RoomRoomTranscriptions`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateRoomTranscriptionsRequest` | `src/TwilioSdk/Requests/VideoV1Transcriptions/UpdateRoomTranscriptionsRequest.cs` |
| `RoomTranscriptionsEnumStatus` | `src/TwilioSdk/Models/Enums/RoomTranscriptionsEnumStatus.cs` |
| `VideoV1RoomRoomTranscriptions` | `src/TwilioSdk/Models/VideoV1RoomRoomTranscriptions.cs` |


<!-- Generated file — do not edit; regenerated with the SDK. -->

# VideoV1PublishedTrack — operations

Accessor: `client.VideoV1PublishedTrack` · Source: `src/TwilioSdk/Api/VideoV1PublishedTrack.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchRoomParticipantPublishedTrack

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchRoomParticipantPublishedTrack(FetchRoomParticipantPublishedTrackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoomSid`, `ParticipantSid`, `Sid`
- **Returns**: `VideoV1RoomRoomParticipantRoomParticipantPublishedTrack`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchRoomParticipantPublishedTrackRequest` | `src/TwilioSdk/Requests/VideoV1PublishedTrack/FetchRoomParticipantPublishedTrackRequest.cs` |
| `VideoV1RoomRoomParticipantRoomParticipantPublishedTrack` | `src/TwilioSdk/Models/VideoV1RoomRoomParticipantRoomParticipantPublishedTrack.cs` |

### ListRoomParticipantPublishedTrack

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListRoomParticipantPublishedTrack(ListRoomParticipantPublishedTrackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoomSid`, `ParticipantSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListRoomParticipantPublishedTrackResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListRoomParticipantPublishedTrackRequest` | `src/TwilioSdk/Requests/VideoV1PublishedTrack/ListRoomParticipantPublishedTrackRequest.cs` |
| `ListRoomParticipantPublishedTrackResponse` | `src/TwilioSdk/Models/ListRoomParticipantPublishedTrackResponse.cs` |


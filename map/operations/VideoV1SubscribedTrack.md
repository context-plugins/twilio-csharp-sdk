<!-- Generated file — do not edit; regenerated with the SDK. -->

# VideoV1SubscribedTrack — operations

Accessor: `client.VideoV1SubscribedTrack` · Source: `src/TwilioSdk/Api/VideoV1SubscribedTrack.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchRoomParticipantSubscribedTrack

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchRoomParticipantSubscribedTrack(FetchRoomParticipantSubscribedTrackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoomSid`, `ParticipantSid`, `Sid`
- **Returns**: `VideoV1RoomRoomParticipantRoomParticipantSubscribedTrack`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchRoomParticipantSubscribedTrackRequest` | `src/TwilioSdk/Requests/VideoV1SubscribedTrack/FetchRoomParticipantSubscribedTrackRequest.cs` |
| `VideoV1RoomRoomParticipantRoomParticipantSubscribedTrack` | `src/TwilioSdk/Models/VideoV1RoomRoomParticipantRoomParticipantSubscribedTrack.cs` |

### ListRoomParticipantSubscribedTrack

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListRoomParticipantSubscribedTrack(ListRoomParticipantSubscribedTrackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoomSid`, `ParticipantSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListRoomParticipantSubscribedTrackResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListRoomParticipantSubscribedTrackRequest` | `src/TwilioSdk/Requests/VideoV1SubscribedTrack/ListRoomParticipantSubscribedTrackRequest.cs` |
| `ListRoomParticipantSubscribedTrackResponse` | `src/TwilioSdk/Models/ListRoomParticipantSubscribedTrackResponse.cs` |


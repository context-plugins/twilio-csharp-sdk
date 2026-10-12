<!-- Generated file — do not edit; regenerated with the SDK. -->

# VideoV1Anonymize — operations

Accessor: `client.VideoV1Anonymize` · Source: `src/TwilioSdk/Api/VideoV1Anonymize.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### UpdateRoomParticipantAnonymize

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateRoomParticipantAnonymize(UpdateRoomParticipantAnonymizeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoomSid`, `Sid`
- **Returns**: `VideoV1RoomRoomParticipantRoomParticipantAnonymize`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateRoomParticipantAnonymizeRequest` | `src/TwilioSdk/Requests/VideoV1Anonymize/UpdateRoomParticipantAnonymizeRequest.cs` |
| `VideoV1RoomRoomParticipantRoomParticipantAnonymize` | `src/TwilioSdk/Models/VideoV1RoomRoomParticipantRoomParticipantAnonymize.cs` |


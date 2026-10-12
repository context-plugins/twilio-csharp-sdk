<!-- Generated file — do not edit; regenerated with the SDK. -->

# VideoV1SubscribeRules — operations

Accessor: `client.VideoV1SubscribeRules` · Source: `src/TwilioSdk/Api/VideoV1SubscribeRules.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchRoomParticipantSubscribeRule

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchRoomParticipantSubscribeRule(FetchRoomParticipantSubscribeRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoomSid`, `ParticipantSid`
- **Returns**: `VideoV1RoomRoomParticipantRoomParticipantSubscribeRule`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchRoomParticipantSubscribeRuleRequest` | `src/TwilioSdk/Requests/VideoV1SubscribeRules/FetchRoomParticipantSubscribeRuleRequest.cs` |
| `VideoV1RoomRoomParticipantRoomParticipantSubscribeRule` | `src/TwilioSdk/Models/VideoV1RoomRoomParticipantRoomParticipantSubscribeRule.cs` |

### UpdateRoomParticipantSubscribeRule

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateRoomParticipantSubscribeRule(UpdateRoomParticipantSubscribeRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoomSid`, `ParticipantSid`
- **Returns**: `VideoV1RoomRoomParticipantRoomParticipantSubscribeRule`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateRoomParticipantSubscribeRuleRequest` | `src/TwilioSdk/Requests/VideoV1SubscribeRules/UpdateRoomParticipantSubscribeRuleRequest.cs` |
| `VideoV1RoomRoomParticipantRoomParticipantSubscribeRule` | `src/TwilioSdk/Models/VideoV1RoomRoomParticipantRoomParticipantSubscribeRule.cs` |


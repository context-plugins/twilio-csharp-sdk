<!-- Generated file — do not edit; regenerated with the SDK. -->

# InsightsV1Participant — operations

Accessor: `client.InsightsV1Participant` · Source: `src/TwilioSdk/Api/InsightsV1Participant.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchVideoParticipantSummary

- **Server group**: `Default14`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchVideoParticipantSummary(FetchVideoParticipantSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoomSid`, `ParticipantSid`
- **Returns**: `InsightsV1VideoRoomSummaryVideoParticipantSummary`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchVideoParticipantSummaryRequest` | `src/TwilioSdk/Requests/InsightsV1Participant/FetchVideoParticipantSummaryRequest.cs` |
| `InsightsV1VideoRoomSummaryVideoParticipantSummary` | `src/TwilioSdk/Models/InsightsV1VideoRoomSummaryVideoParticipantSummary.cs` |

### ListVideoParticipantSummary

- **Server group**: `Default14`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListVideoParticipantSummary(ListVideoParticipantSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoomSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListVideoParticipantSummaryResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListVideoParticipantSummaryRequest` | `src/TwilioSdk/Requests/InsightsV1Participant/ListVideoParticipantSummaryRequest.cs` |
| `ListVideoParticipantSummaryResponse` | `src/TwilioSdk/Models/ListVideoParticipantSummaryResponse.cs` |


<!-- Generated file — do not edit; regenerated with the SDK. -->

# InsightsV1ConferenceParticipant — operations

Accessor: `client.InsightsV1ConferenceParticipant` · Source: `src/TwilioSdk/Api/InsightsV1ConferenceParticipant.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchConferenceParticipant

- **Server group**: `Default14`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchConferenceParticipant(FetchConferenceParticipantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConferenceSid`, `ParticipantSid`
- **Query params (wire ← C#)**: `Events` ← `Events`, `Metrics` ← `Metrics`
- **Returns**: `InsightsV1ConferenceConferenceParticipant`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchConferenceParticipantRequest` | `src/TwilioSdk/Requests/InsightsV1ConferenceParticipant/FetchConferenceParticipantRequest.cs` |
| `InsightsV1ConferenceConferenceParticipant` | `src/TwilioSdk/Models/InsightsV1ConferenceConferenceParticipant.cs` |

### ListConferenceParticipant

- **Server group**: `Default14`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListConferenceParticipant(ListConferenceParticipantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConferenceSid`
- **Query params (wire ← C#)**: `ParticipantSid` ← `ParticipantSid`, `Label` ← `Label`, `Events` ← `Events`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListConferenceParticipantResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListConferenceParticipantRequest` | `src/TwilioSdk/Requests/InsightsV1ConferenceParticipant/ListConferenceParticipantRequest.cs` |
| `ListConferenceParticipantResponse` | `src/TwilioSdk/Models/ListConferenceParticipantResponse.cs` |


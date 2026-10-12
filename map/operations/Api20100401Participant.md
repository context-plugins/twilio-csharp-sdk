<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401Participant — operations

Accessor: `client.Api20100401Participant` · Source: `src/TwilioSdk/Api/Api20100401Participant.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateParticipant

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateParticipant(CreateParticipantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `ConferenceSid`, `From`, `To`
- **Returns**: `ApiV2010AccountConferenceParticipant`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateParticipantRequest` | `src/TwilioSdk/Requests/Api20100401Participant/CreateParticipantRequest.cs` |
| `StatusCallbackMethod16` | `src/TwilioSdk/Models/Enums/StatusCallbackMethod16.cs` |
| `WaitMethod` | `src/TwilioSdk/Models/Enums/WaitMethod.cs` |
| `ConferenceStatusCallbackMethod` | `src/TwilioSdk/Models/Enums/ConferenceStatusCallbackMethod.cs` |
| `RecordingStatusCallbackMethod2` | `src/TwilioSdk/Models/Enums/RecordingStatusCallbackMethod2.cs` |
| `ConferenceRecordingStatusCallbackMethod` | `src/TwilioSdk/Models/Enums/ConferenceRecordingStatusCallbackMethod.cs` |
| `AmdStatusCallbackMethod` | `src/TwilioSdk/Models/Enums/AmdStatusCallbackMethod.cs` |
| `ApiV2010AccountConferenceParticipant` | `src/TwilioSdk/Models/ApiV2010AccountConferenceParticipant.cs` |

### DeleteParticipant

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteParticipant(DeleteParticipantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `ConferenceSid`, `CallSid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteParticipantRequest` | `src/TwilioSdk/Requests/Api20100401Participant/DeleteParticipantRequest.cs` |

### FetchParticipant

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchParticipant(FetchParticipantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `ConferenceSid`, `CallSid`
- **Returns**: `ApiV2010AccountConferenceParticipant`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchParticipantRequest` | `src/TwilioSdk/Requests/Api20100401Participant/FetchParticipantRequest.cs` |
| `ApiV2010AccountConferenceParticipant` | `src/TwilioSdk/Models/ApiV2010AccountConferenceParticipant.cs` |

### ListParticipant

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListParticipant(ListParticipantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `ConferenceSid`
- **Query params (wire ← C#)**: `Muted` ← `Muted`, `Hold` ← `Hold`, `Coaching` ← `Coaching`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListParticipantResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListParticipantRequest` | `src/TwilioSdk/Requests/Api20100401Participant/ListParticipantRequest.cs` |
| `ListParticipantResponse` | `src/TwilioSdk/Models/ListParticipantResponse.cs` |

### UpdateParticipant

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateParticipant(UpdateParticipantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `ConferenceSid`, `CallSid`
- **Returns**: `ApiV2010AccountConferenceParticipant`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateParticipantRequest` | `src/TwilioSdk/Requests/Api20100401Participant/UpdateParticipantRequest.cs` |
| `HoldMethod` | `src/TwilioSdk/Models/Enums/HoldMethod.cs` |
| `AnnounceMethod1` | `src/TwilioSdk/Models/Enums/AnnounceMethod1.cs` |
| `WaitMethod` | `src/TwilioSdk/Models/Enums/WaitMethod.cs` |
| `ApiV2010AccountConferenceParticipant` | `src/TwilioSdk/Models/ApiV2010AccountConferenceParticipant.cs` |


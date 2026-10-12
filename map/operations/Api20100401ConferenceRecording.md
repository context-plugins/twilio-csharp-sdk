<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401ConferenceRecording — operations

Accessor: `client.Api20100401ConferenceRecording` · Source: `src/TwilioSdk/Api/Api20100401ConferenceRecording.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteConferenceRecording

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteConferenceRecording(DeleteConferenceRecordingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `ConferenceSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteConferenceRecordingRequest` | `src/TwilioSdk/Requests/Api20100401ConferenceRecording/DeleteConferenceRecordingRequest.cs` |

### FetchConferenceRecording

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchConferenceRecording(FetchConferenceRecordingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `ConferenceSid`, `Sid`
- **Returns**: `ApiV2010AccountConferenceConferenceRecording`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchConferenceRecordingRequest` | `src/TwilioSdk/Requests/Api20100401ConferenceRecording/FetchConferenceRecordingRequest.cs` |
| `ApiV2010AccountConferenceConferenceRecording` | `src/TwilioSdk/Models/ApiV2010AccountConferenceConferenceRecording.cs` |

### ListConferenceRecording

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListConferenceRecording(ListConferenceRecordingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `ConferenceSid`
- **Query params (wire ← C#)**: `DateCreated` ← `DateCreated`, `DateCreated<` ← `DateCreatedQuery`, `DateCreated>` ← `DateCreatedQueryQuery`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListConferenceRecordingResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListConferenceRecordingRequest` | `src/TwilioSdk/Requests/Api20100401ConferenceRecording/ListConferenceRecordingRequest.cs` |
| `ListConferenceRecordingResponse` | `src/TwilioSdk/Models/ListConferenceRecordingResponse.cs` |

### UpdateConferenceRecording

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateConferenceRecording(UpdateConferenceRecordingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `ConferenceSid`, `Sid`, `Status`
- **Returns**: `ApiV2010AccountConferenceConferenceRecording`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateConferenceRecordingRequest` | `src/TwilioSdk/Requests/Api20100401ConferenceRecording/UpdateConferenceRecordingRequest.cs` |
| `ConferenceRecordingEnumStatus` | `src/TwilioSdk/Models/Enums/ConferenceRecordingEnumStatus.cs` |
| `ApiV2010AccountConferenceConferenceRecording` | `src/TwilioSdk/Models/ApiV2010AccountConferenceConferenceRecording.cs` |


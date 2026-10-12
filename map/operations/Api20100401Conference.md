<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401Conference — operations

Accessor: `client.Api20100401Conference` · Source: `src/TwilioSdk/Api/Api20100401Conference.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchConference

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchConference(FetchConferenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `ApiV2010AccountConference`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchConferenceRequest` | `src/TwilioSdk/Requests/Api20100401Conference/FetchConferenceRequest.cs` |
| `ApiV2010AccountConference` | `src/TwilioSdk/Models/ApiV2010AccountConference.cs` |

### ListConference

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListConference(ListConferenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Query params (wire ← C#)**: `DateCreated` ← `DateCreated`, `DateCreated<` ← `DateCreatedQuery`, `DateCreated>` ← `DateCreatedQueryQuery`, `DateUpdated` ← `DateUpdated`, `DateUpdated<` ← `DateUpdatedQuery`, `DateUpdated>` ← `DateUpdatedQueryQuery`, `FriendlyName` ← `FriendlyName`, `Status` ← `Status`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListConferenceResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListConferenceRequest` | `src/TwilioSdk/Requests/Api20100401Conference/ListConferenceRequest.cs` |
| `ConferenceEnumStatus` | `src/TwilioSdk/Models/Enums/ConferenceEnumStatus.cs` |
| `ListConferenceResponse` | `src/TwilioSdk/Models/ListConferenceResponse.cs` |

### UpdateConference

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateConference(UpdateConferenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `ApiV2010AccountConference`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateConferenceRequest` | `src/TwilioSdk/Requests/Api20100401Conference/UpdateConferenceRequest.cs` |
| `ConferenceEnumUpdateStatus` | `src/TwilioSdk/Models/Enums/ConferenceEnumUpdateStatus.cs` |
| `AnnounceMethod` | `src/TwilioSdk/Models/Enums/AnnounceMethod.cs` |
| `ApiV2010AccountConference` | `src/TwilioSdk/Models/ApiV2010AccountConference.cs` |


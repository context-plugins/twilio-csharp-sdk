<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401Recording — operations

Accessor: `client.Api20100401Recording` · Source: `src/TwilioSdk/Api/Api20100401Recording.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteRecording

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteRecording(DeleteRecordingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteRecordingRequest` | `src/TwilioSdk/Requests/Api20100401Recording/DeleteRecordingRequest.cs` |

### FetchRecording

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchRecording(FetchRecordingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Query params (wire ← C#)**: `IncludeSoftDeleted` ← `IncludeSoftDeleted`
- **Returns**: `ApiV2010AccountRecording`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchRecordingRequest` | `src/TwilioSdk/Requests/Api20100401Recording/FetchRecordingRequest.cs` |
| `ApiV2010AccountRecording` | `src/TwilioSdk/Models/ApiV2010AccountRecording.cs` |

### ListRecording

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListRecording(ListRecordingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Query params (wire ← C#)**: `DateCreated` ← `DateCreated`, `DateCreated<` ← `DateCreatedQuery`, `DateCreated>` ← `DateCreatedQueryQuery`, `CallSid` ← `CallSid`, `ConferenceSid` ← `ConferenceSid`, `IncludeSoftDeleted` ← `IncludeSoftDeleted`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListRecordingResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListRecordingRequest` | `src/TwilioSdk/Requests/Api20100401Recording/ListRecordingRequest.cs` |
| `ListRecordingResponse` | `src/TwilioSdk/Models/ListRecordingResponse.cs` |


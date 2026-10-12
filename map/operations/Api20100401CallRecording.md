<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401CallRecording — operations

Accessor: `client.Api20100401CallRecording` · Source: `src/TwilioSdk/Api/Api20100401CallRecording.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCallRecording

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateCallRecording(CreateCallRecordingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `CallSid`
- **Returns**: `ApiV2010AccountCallCallRecording`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateCallRecordingRequest` | `src/TwilioSdk/Requests/Api20100401CallRecording/CreateCallRecordingRequest.cs` |
| `RecordingStatusCallbackMethod1` | `src/TwilioSdk/Models/Enums/RecordingStatusCallbackMethod1.cs` |
| `ApiV2010AccountCallCallRecording` | `src/TwilioSdk/Models/ApiV2010AccountCallCallRecording.cs` |

### DeleteCallRecording

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteCallRecording(DeleteCallRecordingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `CallSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteCallRecordingRequest` | `src/TwilioSdk/Requests/Api20100401CallRecording/DeleteCallRecordingRequest.cs` |

### FetchCallRecording

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchCallRecording(FetchCallRecordingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `CallSid`, `Sid`
- **Returns**: `ApiV2010AccountCallCallRecording`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchCallRecordingRequest` | `src/TwilioSdk/Requests/Api20100401CallRecording/FetchCallRecordingRequest.cs` |
| `ApiV2010AccountCallCallRecording` | `src/TwilioSdk/Models/ApiV2010AccountCallCallRecording.cs` |

### ListCallRecording

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListCallRecording(ListCallRecordingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `CallSid`
- **Query params (wire ← C#)**: `DateCreated` ← `DateCreated`, `DateCreated<` ← `DateCreatedQuery`, `DateCreated>` ← `DateCreatedQueryQuery`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListCallRecordingResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListCallRecordingRequest` | `src/TwilioSdk/Requests/Api20100401CallRecording/ListCallRecordingRequest.cs` |
| `ListCallRecordingResponse` | `src/TwilioSdk/Models/ListCallRecordingResponse.cs` |

### UpdateCallRecording

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateCallRecording(UpdateCallRecordingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `CallSid`, `Sid`, `Status`
- **Returns**: `ApiV2010AccountCallCallRecording`
- **Error**: `ApiException<UpdateCallRecordingError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [408] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCallRecordingRequest` | `src/TwilioSdk/Requests/Api20100401CallRecording/UpdateCallRecordingRequest.cs` |
| `CallRecordingEnumStatus` | `src/TwilioSdk/Models/Enums/CallRecordingEnumStatus.cs` |
| `ApiV2010AccountCallCallRecording` | `src/TwilioSdk/Models/ApiV2010AccountCallCallRecording.cs` |
| `UpdateCallRecordingError` | `src/TwilioSdk/Errors/UpdateCallRecordingError.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |


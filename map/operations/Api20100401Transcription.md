<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401Transcription — operations

Accessor: `client.Api20100401Transcription` · Source: `src/TwilioSdk/Api/Api20100401Transcription.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteTranscription

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteTranscription(DeleteTranscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteTranscriptionRequest` | `src/TwilioSdk/Requests/Api20100401Transcription/DeleteTranscriptionRequest.cs` |

### FetchTranscription

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchTranscription(FetchTranscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `ApiV2010AccountTranscription`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchTranscriptionRequest` | `src/TwilioSdk/Requests/Api20100401Transcription/FetchTranscriptionRequest.cs` |
| `ApiV2010AccountTranscription` | `src/TwilioSdk/Models/ApiV2010AccountTranscription.cs` |

### ListTranscription

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListTranscription(ListTranscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListTranscriptionResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListTranscriptionRequest` | `src/TwilioSdk/Requests/Api20100401Transcription/ListTranscriptionRequest.cs` |
| `ListTranscriptionResponse` | `src/TwilioSdk/Models/ListTranscriptionResponse.cs` |


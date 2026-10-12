<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401RecordingTranscription — operations

Accessor: `client.Api20100401RecordingTranscription` · Source: `src/TwilioSdk/Api/Api20100401RecordingTranscription.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteRecordingTranscription

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteRecordingTranscription(DeleteRecordingTranscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `RecordingSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteRecordingTranscriptionRequest` | `src/TwilioSdk/Requests/Api20100401RecordingTranscription/DeleteRecordingTranscriptionRequest.cs` |

### FetchRecordingTranscription

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchRecordingTranscription(FetchRecordingTranscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `RecordingSid`, `Sid`
- **Returns**: `ApiV2010AccountRecordingRecordingTranscription`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchRecordingTranscriptionRequest` | `src/TwilioSdk/Requests/Api20100401RecordingTranscription/FetchRecordingTranscriptionRequest.cs` |
| `ApiV2010AccountRecordingRecordingTranscription` | `src/TwilioSdk/Models/ApiV2010AccountRecordingRecordingTranscription.cs` |

### ListRecordingTranscription

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListRecordingTranscription(ListRecordingTranscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `RecordingSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListRecordingTranscriptionResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListRecordingTranscriptionRequest` | `src/TwilioSdk/Requests/Api20100401RecordingTranscription/ListRecordingTranscriptionRequest.cs` |
| `ListRecordingTranscriptionResponse` | `src/TwilioSdk/Models/ListRecordingTranscriptionResponse.cs` |


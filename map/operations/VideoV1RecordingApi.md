<!-- Generated file — do not edit; regenerated with the SDK. -->

# VideoV1RecordingApi — operations

Accessor: `client.VideoV1RecordingApi` · Source: `src/TwilioSdk/Api/VideoV1RecordingApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteRecording2

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteRecording2(DeleteRecording2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteRecording2Request` | `src/TwilioSdk/Requests/VideoV1RecordingApi/DeleteRecording2Request.cs` |

### FetchRecording2

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchRecording2(FetchRecording2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `VideoV1Recording`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchRecording2Request` | `src/TwilioSdk/Requests/VideoV1RecordingApi/FetchRecording2Request.cs` |
| `VideoV1Recording` | `src/TwilioSdk/Models/VideoV1Recording.cs` |

### ListRecording2

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListRecording2(ListRecording2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `Status` ← `Status`, `SourceSid` ← `SourceSid`, `GroupingSid` ← `GroupingSid`, `DateCreatedAfter` ← `DateCreatedAfter`, `DateCreatedBefore` ← `DateCreatedBefore`, `MediaType` ← `MediaType`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListRecordingResponse1`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListRecording2Request` | `src/TwilioSdk/Requests/VideoV1RecordingApi/ListRecording2Request.cs` |
| `RecordingEnumStatus1` | `src/TwilioSdk/Models/Enums/RecordingEnumStatus1.cs` |
| `RecordingEnumType` | `src/TwilioSdk/Models/Enums/RecordingEnumType.cs` |
| `ListRecordingResponse1` | `src/TwilioSdk/Models/ListRecordingResponse1.cs` |


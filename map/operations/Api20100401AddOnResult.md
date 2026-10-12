<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401AddOnResult — operations

Accessor: `client.Api20100401AddOnResult` · Source: `src/TwilioSdk/Api/Api20100401AddOnResult.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteRecordingAddOnResult

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteRecordingAddOnResult(DeleteRecordingAddOnResultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `ReferenceSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteRecordingAddOnResultRequest` | `src/TwilioSdk/Requests/Api20100401AddOnResult/DeleteRecordingAddOnResultRequest.cs` |

### FetchRecordingAddOnResult

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchRecordingAddOnResult(FetchRecordingAddOnResultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `ReferenceSid`, `Sid`
- **Returns**: `ApiV2010AccountRecordingRecordingAddOnResult`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchRecordingAddOnResultRequest` | `src/TwilioSdk/Requests/Api20100401AddOnResult/FetchRecordingAddOnResultRequest.cs` |
| `ApiV2010AccountRecordingRecordingAddOnResult` | `src/TwilioSdk/Models/ApiV2010AccountRecordingRecordingAddOnResult.cs` |

### ListRecordingAddOnResult

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListRecordingAddOnResult(ListRecordingAddOnResultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `ReferenceSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListRecordingAddOnResultResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListRecordingAddOnResultRequest` | `src/TwilioSdk/Requests/Api20100401AddOnResult/ListRecordingAddOnResultRequest.cs` |
| `ListRecordingAddOnResultResponse` | `src/TwilioSdk/Models/ListRecordingAddOnResultResponse.cs` |


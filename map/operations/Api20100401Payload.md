<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401Payload — operations

Accessor: `client.Api20100401Payload` · Source: `src/TwilioSdk/Api/Api20100401Payload.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteRecordingAddOnResultPayload

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteRecordingAddOnResultPayload(DeleteRecordingAddOnResultPayloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `ReferenceSid`, `AddOnResultSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteRecordingAddOnResultPayloadRequest` | `src/TwilioSdk/Requests/Api20100401Payload/DeleteRecordingAddOnResultPayloadRequest.cs` |

### FetchRecordingAddOnResultPayload

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchRecordingAddOnResultPayload(FetchRecordingAddOnResultPayloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `ReferenceSid`, `AddOnResultSid`, `Sid`
- **Returns**: `ApiV2010AccountRecordingRecordingAddOnResultRecordingAddOnResultPayload`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchRecordingAddOnResultPayloadRequest` | `src/TwilioSdk/Requests/Api20100401Payload/FetchRecordingAddOnResultPayloadRequest.cs` |
| `ApiV2010AccountRecordingRecordingAddOnResultRecordingAddOnResultPayload` | `src/TwilioSdk/Models/ApiV2010AccountRecordingRecordingAddOnResultRecordingAddOnResultPayload.cs` |

### ListRecordingAddOnResultPayload

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListRecordingAddOnResultPayload(ListRecordingAddOnResultPayloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `ReferenceSid`, `AddOnResultSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListRecordingAddOnResultPayloadResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListRecordingAddOnResultPayloadRequest` | `src/TwilioSdk/Requests/Api20100401Payload/ListRecordingAddOnResultPayloadRequest.cs` |
| `ListRecordingAddOnResultPayloadResponse` | `src/TwilioSdk/Models/ListRecordingAddOnResultPayloadResponse.cs` |


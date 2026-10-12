<!-- Generated file — do not edit; regenerated with the SDK. -->

# VideoV1RecordingSettingsApi — operations

Accessor: `client.VideoV1RecordingSettingsApi` · Source: `src/TwilioSdk/Api/VideoV1RecordingSettingsApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateRecordingSettings

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateRecordingSettings(CreateRecordingSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FriendlyName`
- **Returns**: `VideoV1RecordingSettings`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateRecordingSettingsRequest` | `src/TwilioSdk/Requests/VideoV1RecordingSettingsApi/CreateRecordingSettingsRequest.cs` |
| `VideoV1RecordingSettings` | `src/TwilioSdk/Models/VideoV1RecordingSettings.cs` |

### FetchRecordingSettings

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchRecordingSettings(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `VideoV1RecordingSettings`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `VideoV1RecordingSettings` | `src/TwilioSdk/Models/VideoV1RecordingSettings.cs` |


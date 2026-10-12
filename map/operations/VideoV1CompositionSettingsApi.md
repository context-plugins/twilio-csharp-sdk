<!-- Generated file — do not edit; regenerated with the SDK. -->

# VideoV1CompositionSettingsApi — operations

Accessor: `client.VideoV1CompositionSettingsApi` · Source: `src/TwilioSdk/Api/VideoV1CompositionSettingsApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCompositionSettings

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateCompositionSettings(CreateCompositionSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FriendlyName`
- **Returns**: `VideoV1CompositionSettings`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateCompositionSettingsRequest` | `src/TwilioSdk/Requests/VideoV1CompositionSettingsApi/CreateCompositionSettingsRequest.cs` |
| `VideoV1CompositionSettings` | `src/TwilioSdk/Models/VideoV1CompositionSettings.cs` |

### FetchCompositionSettings

- **Server group**: `Default6`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchCompositionSettings(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `VideoV1CompositionSettings`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `VideoV1CompositionSettings` | `src/TwilioSdk/Models/VideoV1CompositionSettings.cs` |


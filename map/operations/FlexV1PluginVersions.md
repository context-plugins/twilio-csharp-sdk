<!-- Generated file — do not edit; regenerated with the SDK. -->

# FlexV1PluginVersions — operations

Accessor: `client.FlexV1PluginVersions` · Source: `src/TwilioSdk/Api/FlexV1PluginVersions.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePluginVersion

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreatePluginVersion(CreatePluginVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PluginSid`, `Version`, `PluginUrl`
- **Returns**: `FlexV1PluginPluginVersion`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreatePluginVersionRequest` | `src/TwilioSdk/Requests/FlexV1PluginVersions/CreatePluginVersionRequest.cs` |
| `FlexV1PluginPluginVersion` | `src/TwilioSdk/Models/FlexV1PluginPluginVersion.cs` |

### FetchPluginVersion

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchPluginVersion(FetchPluginVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PluginSid`, `Sid`
- **Returns**: `FlexV1PluginPluginVersion`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchPluginVersionRequest` | `src/TwilioSdk/Requests/FlexV1PluginVersions/FetchPluginVersionRequest.cs` |
| `FlexV1PluginPluginVersion` | `src/TwilioSdk/Models/FlexV1PluginPluginVersion.cs` |

### ListPluginVersion

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListPluginVersion(ListPluginVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PluginSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListPluginVersionResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListPluginVersionRequest` | `src/TwilioSdk/Requests/FlexV1PluginVersions/ListPluginVersionRequest.cs` |
| `ListPluginVersionResponse` | `src/TwilioSdk/Models/ListPluginVersionResponse.cs` |


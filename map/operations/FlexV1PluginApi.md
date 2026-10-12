<!-- Generated file — do not edit; regenerated with the SDK. -->

# FlexV1PluginApi — operations

Accessor: `client.FlexV1PluginApi` · Source: `src/TwilioSdk/Api/FlexV1PluginApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePlugin

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreatePlugin(CreatePluginRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UniqueName`
- **Returns**: `FlexV1Plugin`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreatePluginRequest` | `src/TwilioSdk/Requests/FlexV1PluginApi/CreatePluginRequest.cs` |
| `FlexV1Plugin` | `src/TwilioSdk/Models/FlexV1Plugin.cs` |

### FetchPlugin

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchPlugin(FetchPluginRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `FlexV1Plugin`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchPluginRequest` | `src/TwilioSdk/Requests/FlexV1PluginApi/FetchPluginRequest.cs` |
| `FlexV1Plugin` | `src/TwilioSdk/Models/FlexV1Plugin.cs` |

### ListPlugin

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListPlugin(ListPluginRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListPluginResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListPluginRequest` | `src/TwilioSdk/Requests/FlexV1PluginApi/ListPluginRequest.cs` |
| `ListPluginResponse` | `src/TwilioSdk/Models/ListPluginResponse.cs` |

### UpdatePlugin

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdatePlugin(UpdatePluginRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `FlexV1Plugin`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdatePluginRequest` | `src/TwilioSdk/Requests/FlexV1PluginApi/UpdatePluginRequest.cs` |
| `FlexV1Plugin` | `src/TwilioSdk/Models/FlexV1Plugin.cs` |


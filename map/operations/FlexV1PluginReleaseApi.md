<!-- Generated file — do not edit; regenerated with the SDK. -->

# FlexV1PluginReleaseApi — operations

Accessor: `client.FlexV1PluginReleaseApi` · Source: `src/TwilioSdk/Api/FlexV1PluginReleaseApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePluginRelease

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreatePluginRelease(CreatePluginReleaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConfigurationId`
- **Returns**: `FlexV1PluginRelease`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreatePluginReleaseRequest` | `src/TwilioSdk/Requests/FlexV1PluginReleaseApi/CreatePluginReleaseRequest.cs` |
| `FlexV1PluginRelease` | `src/TwilioSdk/Models/FlexV1PluginRelease.cs` |

### FetchPluginRelease

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchPluginRelease(FetchPluginReleaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `FlexV1PluginRelease`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchPluginReleaseRequest` | `src/TwilioSdk/Requests/FlexV1PluginReleaseApi/FetchPluginReleaseRequest.cs` |
| `FlexV1PluginRelease` | `src/TwilioSdk/Models/FlexV1PluginRelease.cs` |

### ListPluginRelease

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListPluginRelease(ListPluginReleaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListPluginReleaseResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListPluginReleaseRequest` | `src/TwilioSdk/Requests/FlexV1PluginReleaseApi/ListPluginReleaseRequest.cs` |
| `ListPluginReleaseResponse` | `src/TwilioSdk/Models/ListPluginReleaseResponse.cs` |


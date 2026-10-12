<!-- Generated file — do not edit; regenerated with the SDK. -->

# FlexV1PluginConfigurationApi — operations

Accessor: `client.FlexV1PluginConfigurationApi` · Source: `src/TwilioSdk/Api/FlexV1PluginConfigurationApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePluginConfiguration

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreatePluginConfiguration(CreatePluginConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `FlexV1PluginConfiguration`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreatePluginConfigurationRequest` | `src/TwilioSdk/Requests/FlexV1PluginConfigurationApi/CreatePluginConfigurationRequest.cs` |
| `FlexV1PluginConfiguration` | `src/TwilioSdk/Models/FlexV1PluginConfiguration.cs` |

### FetchPluginConfiguration

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchPluginConfiguration(FetchPluginConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `FlexV1PluginConfiguration`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchPluginConfigurationRequest` | `src/TwilioSdk/Requests/FlexV1PluginConfigurationApi/FetchPluginConfigurationRequest.cs` |
| `FlexV1PluginConfiguration` | `src/TwilioSdk/Models/FlexV1PluginConfiguration.cs` |

### ListPluginConfiguration

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListPluginConfiguration(ListPluginConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListPluginConfigurationResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListPluginConfigurationRequest` | `src/TwilioSdk/Requests/FlexV1PluginConfigurationApi/ListPluginConfigurationRequest.cs` |
| `ListPluginConfigurationResponse` | `src/TwilioSdk/Models/ListPluginConfigurationResponse.cs` |


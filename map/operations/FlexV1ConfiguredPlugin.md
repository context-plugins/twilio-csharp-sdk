<!-- Generated file — do not edit; regenerated with the SDK. -->

# FlexV1ConfiguredPlugin — operations

Accessor: `client.FlexV1ConfiguredPlugin` · Source: `src/TwilioSdk/Api/FlexV1ConfiguredPlugin.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchConfiguredPlugin

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchConfiguredPlugin(FetchConfiguredPluginRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConfigurationSid`, `PluginSid`
- **Returns**: `FlexV1PluginConfigurationConfiguredPlugin`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchConfiguredPluginRequest` | `src/TwilioSdk/Requests/FlexV1ConfiguredPlugin/FetchConfiguredPluginRequest.cs` |
| `FlexV1PluginConfigurationConfiguredPlugin` | `src/TwilioSdk/Models/FlexV1PluginConfigurationConfiguredPlugin.cs` |

### ListConfiguredPlugin

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListConfiguredPlugin(ListConfiguredPluginRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConfigurationSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListConfiguredPluginResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListConfiguredPluginRequest` | `src/TwilioSdk/Requests/FlexV1ConfiguredPlugin/ListConfiguredPluginRequest.cs` |
| `ListConfiguredPluginResponse` | `src/TwilioSdk/Models/ListConfiguredPluginResponse.cs` |


<!-- Generated file — do not edit; regenerated with the SDK. -->

# ConversationsV1ConfigurationApi — operations

Accessor: `client.ConversationsV1ConfigurationApi` · Source: `src/TwilioSdk/Api/ConversationsV1ConfigurationApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchConfiguration

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchConfiguration(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ConversationsV1Configuration`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ConversationsV1Configuration` | `src/TwilioSdk/Models/ConversationsV1Configuration.cs` |

### FetchServiceConfiguration

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchServiceConfiguration(FetchServiceConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`
- **Returns**: `ConversationsV1ServiceServiceConfiguration`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchServiceConfigurationRequest` | `src/TwilioSdk/Requests/ConversationsV1ConfigurationApi/FetchServiceConfigurationRequest.cs` |
| `ConversationsV1ServiceServiceConfiguration` | `src/TwilioSdk/Models/ConversationsV1ServiceServiceConfiguration.cs` |

### UpdateConfiguration

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateConfiguration(UpdateConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ConversationsV1Configuration`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateConfigurationRequest` | `src/TwilioSdk/Requests/ConversationsV1ConfigurationApi/UpdateConfigurationRequest.cs` |
| `ConversationsV1Configuration` | `src/TwilioSdk/Models/ConversationsV1Configuration.cs` |

### UpdateServiceConfiguration

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateServiceConfiguration(UpdateServiceConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`
- **Returns**: `ConversationsV1ServiceServiceConfiguration`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateServiceConfigurationRequest` | `src/TwilioSdk/Requests/ConversationsV1ConfigurationApi/UpdateServiceConfigurationRequest.cs` |
| `ConversationsV1ServiceServiceConfiguration` | `src/TwilioSdk/Models/ConversationsV1ServiceServiceConfiguration.cs` |


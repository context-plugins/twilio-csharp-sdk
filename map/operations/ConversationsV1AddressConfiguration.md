<!-- Generated file — do not edit; regenerated with the SDK. -->

# ConversationsV1AddressConfiguration — operations

Accessor: `client.ConversationsV1AddressConfiguration` · Source: `src/TwilioSdk/Api/ConversationsV1AddressConfiguration.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateConfigurationAddress

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateConfigurationAddress(CreateConfigurationAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Type`, `Address`
- **Returns**: `ConversationsV1ConfigurationAddress`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateConfigurationAddressRequest` | `src/TwilioSdk/Requests/ConversationsV1AddressConfiguration/CreateConfigurationAddressRequest.cs` |
| `ConfigurationAddressEnumType` | `src/TwilioSdk/Models/Enums/ConfigurationAddressEnumType.cs` |
| `ConfigurationAddressEnumAutoCreationType` | `src/TwilioSdk/Models/Enums/ConfigurationAddressEnumAutoCreationType.cs` |
| `ConfigurationAddressEnumMethod` | `src/TwilioSdk/Models/Enums/ConfigurationAddressEnumMethod.cs` |
| `ConversationsV1ConfigurationAddress` | `src/TwilioSdk/Models/ConversationsV1ConfigurationAddress.cs` |

### DeleteConfigurationAddress

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteConfigurationAddress(DeleteConfigurationAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteConfigurationAddressRequest` | `src/TwilioSdk/Requests/ConversationsV1AddressConfiguration/DeleteConfigurationAddressRequest.cs` |

### FetchConfigurationAddress

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchConfigurationAddress(FetchConfigurationAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `ConversationsV1ConfigurationAddress`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchConfigurationAddressRequest` | `src/TwilioSdk/Requests/ConversationsV1AddressConfiguration/FetchConfigurationAddressRequest.cs` |
| `ConversationsV1ConfigurationAddress` | `src/TwilioSdk/Models/ConversationsV1ConfigurationAddress.cs` |

### ListConfigurationAddress

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListConfigurationAddress(ListConfigurationAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `Type` ← `Type`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListConfigurationAddressResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListConfigurationAddressRequest` | `src/TwilioSdk/Requests/ConversationsV1AddressConfiguration/ListConfigurationAddressRequest.cs` |
| `ListConfigurationAddressResponse` | `src/TwilioSdk/Models/ListConfigurationAddressResponse.cs` |

### UpdateConfigurationAddress

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateConfigurationAddress(UpdateConfigurationAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `ConversationsV1ConfigurationAddress`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateConfigurationAddressRequest` | `src/TwilioSdk/Requests/ConversationsV1AddressConfiguration/UpdateConfigurationAddressRequest.cs` |
| `ConfigurationAddressEnumAutoCreationType` | `src/TwilioSdk/Models/Enums/ConfigurationAddressEnumAutoCreationType.cs` |
| `ConfigurationAddressEnumMethod` | `src/TwilioSdk/Models/Enums/ConfigurationAddressEnumMethod.cs` |
| `ConversationsV1ConfigurationAddress` | `src/TwilioSdk/Models/ConversationsV1ConfigurationAddress.cs` |


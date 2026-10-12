<!-- Generated file — do not edit; regenerated with the SDK. -->

# VerifyV2MessagingConfiguration — operations

Accessor: `client.VerifyV2MessagingConfiguration` · Source: `src/TwilioSdk/Api/VerifyV2MessagingConfiguration.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateMessagingConfiguration

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateMessagingConfiguration(CreateMessagingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Country`, `MessagingServiceSid`
- **Returns**: `VerifyV2ServiceMessagingConfiguration`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateMessagingConfigurationRequest` | `src/TwilioSdk/Requests/VerifyV2MessagingConfiguration/CreateMessagingConfigurationRequest.cs` |
| `VerifyV2ServiceMessagingConfiguration` | `src/TwilioSdk/Models/VerifyV2ServiceMessagingConfiguration.cs` |

### DeleteMessagingConfiguration

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteMessagingConfiguration(DeleteMessagingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Country`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteMessagingConfigurationRequest` | `src/TwilioSdk/Requests/VerifyV2MessagingConfiguration/DeleteMessagingConfigurationRequest.cs` |

### FetchMessagingConfiguration

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchMessagingConfiguration(FetchMessagingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Country`
- **Returns**: `VerifyV2ServiceMessagingConfiguration`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchMessagingConfigurationRequest` | `src/TwilioSdk/Requests/VerifyV2MessagingConfiguration/FetchMessagingConfigurationRequest.cs` |
| `VerifyV2ServiceMessagingConfiguration` | `src/TwilioSdk/Models/VerifyV2ServiceMessagingConfiguration.cs` |

### ListMessagingConfiguration

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListMessagingConfiguration(ListMessagingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListMessagingConfigurationResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListMessagingConfigurationRequest` | `src/TwilioSdk/Requests/VerifyV2MessagingConfiguration/ListMessagingConfigurationRequest.cs` |
| `ListMessagingConfigurationResponse` | `src/TwilioSdk/Models/ListMessagingConfigurationResponse.cs` |

### UpdateMessagingConfiguration

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateMessagingConfiguration(UpdateMessagingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Country`, `MessagingServiceSid`
- **Returns**: `VerifyV2ServiceMessagingConfiguration`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateMessagingConfigurationRequest` | `src/TwilioSdk/Requests/VerifyV2MessagingConfiguration/UpdateMessagingConfigurationRequest.cs` |
| `VerifyV2ServiceMessagingConfiguration` | `src/TwilioSdk/Models/VerifyV2ServiceMessagingConfiguration.cs` |


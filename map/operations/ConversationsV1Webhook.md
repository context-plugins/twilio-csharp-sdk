<!-- Generated file — do not edit; regenerated with the SDK. -->

# ConversationsV1Webhook — operations

Accessor: `client.ConversationsV1Webhook` · Source: `src/TwilioSdk/Api/ConversationsV1Webhook.cs` · 14 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateConversationScopedWebhook

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateConversationScopedWebhook(CreateConversationScopedWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConversationSid`, `Target`
- **Returns**: `ConversationsV1ConversationConversationScopedWebhook`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateConversationScopedWebhookRequest` | `src/TwilioSdk/Requests/ConversationsV1Webhook/CreateConversationScopedWebhookRequest.cs` |
| `ConversationScopedWebhookEnumTarget` | `src/TwilioSdk/Models/Enums/ConversationScopedWebhookEnumTarget.cs` |
| `ConversationScopedWebhookEnumMethod` | `src/TwilioSdk/Models/Enums/ConversationScopedWebhookEnumMethod.cs` |
| `ConversationsV1ConversationConversationScopedWebhook` | `src/TwilioSdk/Models/ConversationsV1ConversationConversationScopedWebhook.cs` |

### CreateServiceConversationScopedWebhook

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateServiceConversationScopedWebhook(CreateServiceConversationScopedWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `ConversationSid`, `Target`
- **Returns**: `ConversationsV1ServiceServiceConversationServiceConversationScopedWebhook`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateServiceConversationScopedWebhookRequest` | `src/TwilioSdk/Requests/ConversationsV1Webhook/CreateServiceConversationScopedWebhookRequest.cs` |
| `ServiceConversationScopedWebhookEnumTarget` | `src/TwilioSdk/Models/Enums/ServiceConversationScopedWebhookEnumTarget.cs` |
| `ServiceConversationScopedWebhookEnumMethod` | `src/TwilioSdk/Models/Enums/ServiceConversationScopedWebhookEnumMethod.cs` |
| `ConversationsV1ServiceServiceConversationServiceConversationScopedWebhook` | `src/TwilioSdk/Models/ConversationsV1ServiceServiceConversationServiceConversationScopedWebhook.cs` |

### DeleteConversationScopedWebhook

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteConversationScopedWebhook(DeleteConversationScopedWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConversationSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteConversationScopedWebhookRequest` | `src/TwilioSdk/Requests/ConversationsV1Webhook/DeleteConversationScopedWebhookRequest.cs` |

### DeleteServiceConversationScopedWebhook

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteServiceConversationScopedWebhook(DeleteServiceConversationScopedWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `ConversationSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteServiceConversationScopedWebhookRequest` | `src/TwilioSdk/Requests/ConversationsV1Webhook/DeleteServiceConversationScopedWebhookRequest.cs` |

### FetchConfigurationWebhook

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchConfigurationWebhook(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ConversationsV1ConfigurationConfigurationWebhook`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ConversationsV1ConfigurationConfigurationWebhook` | `src/TwilioSdk/Models/ConversationsV1ConfigurationConfigurationWebhook.cs` |

### FetchConversationScopedWebhook

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchConversationScopedWebhook(FetchConversationScopedWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConversationSid`, `Sid`
- **Returns**: `ConversationsV1ConversationConversationScopedWebhook`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchConversationScopedWebhookRequest` | `src/TwilioSdk/Requests/ConversationsV1Webhook/FetchConversationScopedWebhookRequest.cs` |
| `ConversationsV1ConversationConversationScopedWebhook` | `src/TwilioSdk/Models/ConversationsV1ConversationConversationScopedWebhook.cs` |

### FetchServiceConversationScopedWebhook

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchServiceConversationScopedWebhook(FetchServiceConversationScopedWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `ConversationSid`, `Sid`
- **Returns**: `ConversationsV1ServiceServiceConversationServiceConversationScopedWebhook`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchServiceConversationScopedWebhookRequest` | `src/TwilioSdk/Requests/ConversationsV1Webhook/FetchServiceConversationScopedWebhookRequest.cs` |
| `ConversationsV1ServiceServiceConversationServiceConversationScopedWebhook` | `src/TwilioSdk/Models/ConversationsV1ServiceServiceConversationServiceConversationScopedWebhook.cs` |

### FetchServiceWebhookConfiguration

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchServiceWebhookConfiguration(FetchServiceWebhookConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`
- **Returns**: `ConversationsV1ServiceServiceConfigurationServiceWebhookConfiguration`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchServiceWebhookConfigurationRequest` | `src/TwilioSdk/Requests/ConversationsV1Webhook/FetchServiceWebhookConfigurationRequest.cs` |
| `ConversationsV1ServiceServiceConfigurationServiceWebhookConfiguration` | `src/TwilioSdk/Models/ConversationsV1ServiceServiceConfigurationServiceWebhookConfiguration.cs` |

### ListConversationScopedWebhook

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListConversationScopedWebhook(ListConversationScopedWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConversationSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListConversationScopedWebhookResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListConversationScopedWebhookRequest` | `src/TwilioSdk/Requests/ConversationsV1Webhook/ListConversationScopedWebhookRequest.cs` |
| `ListConversationScopedWebhookResponse` | `src/TwilioSdk/Models/ListConversationScopedWebhookResponse.cs` |

### ListServiceConversationScopedWebhook

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListServiceConversationScopedWebhook(ListServiceConversationScopedWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `ConversationSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListServiceConversationScopedWebhookResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListServiceConversationScopedWebhookRequest` | `src/TwilioSdk/Requests/ConversationsV1Webhook/ListServiceConversationScopedWebhookRequest.cs` |
| `ListServiceConversationScopedWebhookResponse` | `src/TwilioSdk/Models/ListServiceConversationScopedWebhookResponse.cs` |

### UpdateConfigurationWebhook

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateConfigurationWebhook(UpdateConfigurationWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ConversationsV1ConfigurationConfigurationWebhook`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateConfigurationWebhookRequest` | `src/TwilioSdk/Requests/ConversationsV1Webhook/UpdateConfigurationWebhookRequest.cs` |
| `ConfigurationWebhookEnumTarget` | `src/TwilioSdk/Models/Enums/ConfigurationWebhookEnumTarget.cs` |
| `ConversationsV1ConfigurationConfigurationWebhook` | `src/TwilioSdk/Models/ConversationsV1ConfigurationConfigurationWebhook.cs` |

### UpdateConversationScopedWebhook

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateConversationScopedWebhook(UpdateConversationScopedWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConversationSid`, `Sid`
- **Returns**: `ConversationsV1ConversationConversationScopedWebhook`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateConversationScopedWebhookRequest` | `src/TwilioSdk/Requests/ConversationsV1Webhook/UpdateConversationScopedWebhookRequest.cs` |
| `ConversationScopedWebhookEnumMethod` | `src/TwilioSdk/Models/Enums/ConversationScopedWebhookEnumMethod.cs` |
| `ConversationsV1ConversationConversationScopedWebhook` | `src/TwilioSdk/Models/ConversationsV1ConversationConversationScopedWebhook.cs` |

### UpdateServiceConversationScopedWebhook

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateServiceConversationScopedWebhook(UpdateServiceConversationScopedWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `ConversationSid`, `Sid`
- **Returns**: `ConversationsV1ServiceServiceConversationServiceConversationScopedWebhook`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateServiceConversationScopedWebhookRequest` | `src/TwilioSdk/Requests/ConversationsV1Webhook/UpdateServiceConversationScopedWebhookRequest.cs` |
| `ServiceConversationScopedWebhookEnumMethod` | `src/TwilioSdk/Models/Enums/ServiceConversationScopedWebhookEnumMethod.cs` |
| `ConversationsV1ServiceServiceConversationServiceConversationScopedWebhook` | `src/TwilioSdk/Models/ConversationsV1ServiceServiceConversationServiceConversationScopedWebhook.cs` |

### UpdateServiceWebhookConfiguration

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateServiceWebhookConfiguration(UpdateServiceWebhookConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`
- **Returns**: `ConversationsV1ServiceServiceConfigurationServiceWebhookConfiguration`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateServiceWebhookConfigurationRequest` | `src/TwilioSdk/Requests/ConversationsV1Webhook/UpdateServiceWebhookConfigurationRequest.cs` |
| `ConversationsV1ServiceServiceConfigurationServiceWebhookConfiguration` | `src/TwilioSdk/Models/ConversationsV1ServiceServiceConfigurationServiceWebhookConfiguration.cs` |


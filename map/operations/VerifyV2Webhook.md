<!-- Generated file — do not edit; regenerated with the SDK. -->

# VerifyV2Webhook — operations

Accessor: `client.VerifyV2Webhook` · Source: `src/TwilioSdk/Api/VerifyV2Webhook.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateWebhook

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateWebhook(CreateWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `FriendlyName`, `EventTypes`, `WebhookUrl`
- **Returns**: `VerifyV2ServiceWebhook`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateWebhookRequest` | `src/TwilioSdk/Requests/VerifyV2Webhook/CreateWebhookRequest.cs` |
| `WebhookEnumStatus` | `src/TwilioSdk/Models/Enums/WebhookEnumStatus.cs` |
| `WebhookEnumVersion` | `src/TwilioSdk/Models/Enums/WebhookEnumVersion.cs` |
| `VerifyV2ServiceWebhook` | `src/TwilioSdk/Models/VerifyV2ServiceWebhook.cs` |

### DeleteWebhook

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteWebhook(DeleteWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteWebhookRequest` | `src/TwilioSdk/Requests/VerifyV2Webhook/DeleteWebhookRequest.cs` |

### FetchWebhook

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchWebhook(FetchWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `VerifyV2ServiceWebhook`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchWebhookRequest` | `src/TwilioSdk/Requests/VerifyV2Webhook/FetchWebhookRequest.cs` |
| `VerifyV2ServiceWebhook` | `src/TwilioSdk/Models/VerifyV2ServiceWebhook.cs` |

### ListWebhook

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListWebhook(ListWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListWebhookResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListWebhookRequest` | `src/TwilioSdk/Requests/VerifyV2Webhook/ListWebhookRequest.cs` |
| `ListWebhookResponse` | `src/TwilioSdk/Models/ListWebhookResponse.cs` |

### UpdateWebhook

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateWebhook(UpdateWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `VerifyV2ServiceWebhook`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateWebhookRequest` | `src/TwilioSdk/Requests/VerifyV2Webhook/UpdateWebhookRequest.cs` |
| `WebhookEnumStatus` | `src/TwilioSdk/Models/Enums/WebhookEnumStatus.cs` |
| `WebhookEnumVersion` | `src/TwilioSdk/Models/Enums/WebhookEnumVersion.cs` |
| `VerifyV2ServiceWebhook` | `src/TwilioSdk/Models/VerifyV2ServiceWebhook.cs` |


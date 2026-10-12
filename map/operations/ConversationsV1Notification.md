<!-- Generated file — do not edit; regenerated with the SDK. -->

# ConversationsV1Notification — operations

Accessor: `client.ConversationsV1Notification` · Source: `src/TwilioSdk/Api/ConversationsV1Notification.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchServiceNotification

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchServiceNotification(FetchServiceNotificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`
- **Returns**: `ConversationsV1ServiceServiceConfigurationServiceNotification`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchServiceNotificationRequest` | `src/TwilioSdk/Requests/ConversationsV1Notification/FetchServiceNotificationRequest.cs` |
| `ConversationsV1ServiceServiceConfigurationServiceNotification` | `src/TwilioSdk/Models/ConversationsV1ServiceServiceConfigurationServiceNotification.cs` |

### UpdateServiceNotification

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateServiceNotification(UpdateServiceNotificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`
- **Returns**: `ConversationsV1ServiceServiceConfigurationServiceNotification`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateServiceNotificationRequest` | `src/TwilioSdk/Requests/ConversationsV1Notification/UpdateServiceNotificationRequest.cs` |
| `ConversationsV1ServiceServiceConfigurationServiceNotification` | `src/TwilioSdk/Models/ConversationsV1ServiceServiceConfigurationServiceNotification.cs` |


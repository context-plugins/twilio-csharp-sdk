<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401Notification — operations

Accessor: `client.Api20100401Notification` · Source: `src/TwilioSdk/Api/Api20100401Notification.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchNotification

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchNotification(FetchNotificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `ApiV2010AccountNotificationInstance`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchNotificationRequest` | `src/TwilioSdk/Requests/Api20100401Notification/FetchNotificationRequest.cs` |
| `ApiV2010AccountNotificationInstance` | `src/TwilioSdk/Models/ApiV2010AccountNotificationInstance.cs` |

### ListNotification

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListNotification(ListNotificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Query params (wire ← C#)**: `Log` ← `Log`, `MessageDate` ← `MessageDate`, `MessageDate<` ← `MessageDateQuery`, `MessageDate>` ← `MessageDateQueryQuery`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListNotificationResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListNotificationRequest` | `src/TwilioSdk/Requests/Api20100401Notification/ListNotificationRequest.cs` |
| `ListNotificationResponse` | `src/TwilioSdk/Models/ListNotificationResponse.cs` |


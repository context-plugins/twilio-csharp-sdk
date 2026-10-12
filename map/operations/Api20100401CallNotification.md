<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401CallNotification — operations

Accessor: `client.Api20100401CallNotification` · Source: `src/TwilioSdk/Api/Api20100401CallNotification.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchCallNotification

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchCallNotification(FetchCallNotificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `CallSid`, `Sid`
- **Returns**: `ApiV2010AccountCallCallNotificationInstance`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchCallNotificationRequest` | `src/TwilioSdk/Requests/Api20100401CallNotification/FetchCallNotificationRequest.cs` |
| `ApiV2010AccountCallCallNotificationInstance` | `src/TwilioSdk/Models/ApiV2010AccountCallCallNotificationInstance.cs` |

### ListCallNotification

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListCallNotification(ListCallNotificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `CallSid`
- **Query params (wire ← C#)**: `Log` ← `Log`, `MessageDate` ← `MessageDate`, `MessageDate<` ← `MessageDateQuery`, `MessageDate>` ← `MessageDateQueryQuery`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListCallNotificationResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListCallNotificationRequest` | `src/TwilioSdk/Requests/Api20100401CallNotification/ListCallNotificationRequest.cs` |
| `ListCallNotificationResponse` | `src/TwilioSdk/Models/ListCallNotificationResponse.cs` |


<!-- Generated file — do not edit; regenerated with the SDK. -->

# VerifyV2Notification — operations

Accessor: `client.VerifyV2Notification` · Source: `src/TwilioSdk/Api/VerifyV2Notification.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateNotification

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateNotification(CreateNotificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Identity`, `ChallengeSid`
- **Returns**: `VerifyV2ServiceEntityChallengeNotification`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateNotificationRequest` | `src/TwilioSdk/Requests/VerifyV2Notification/CreateNotificationRequest.cs` |
| `VerifyV2ServiceEntityChallengeNotification` | `src/TwilioSdk/Models/VerifyV2ServiceEntityChallengeNotification.cs` |


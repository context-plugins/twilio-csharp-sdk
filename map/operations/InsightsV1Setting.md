<!-- Generated file — do not edit; regenerated with the SDK. -->

# InsightsV1Setting — operations

Accessor: `client.InsightsV1Setting` · Source: `src/TwilioSdk/Api/InsightsV1Setting.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchAccountSettings

- **Server group**: `Default14`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchAccountSettings(FetchAccountSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `SubaccountSid` ← `SubaccountSid`
- **Returns**: `InsightsV1AccountSettings`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchAccountSettingsRequest` | `src/TwilioSdk/Requests/InsightsV1Setting/FetchAccountSettingsRequest.cs` |
| `InsightsV1AccountSettings` | `src/TwilioSdk/Models/InsightsV1AccountSettings.cs` |

### UpdateAccountSettings

- **Server group**: `Default14`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateAccountSettings(UpdateAccountSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `InsightsV1AccountSettings`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateAccountSettingsRequest` | `src/TwilioSdk/Requests/InsightsV1Setting/UpdateAccountSettingsRequest.cs` |
| `InsightsV1AccountSettings` | `src/TwilioSdk/Models/InsightsV1AccountSettings.cs` |


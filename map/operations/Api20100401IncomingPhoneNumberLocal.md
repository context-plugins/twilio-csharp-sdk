<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401IncomingPhoneNumberLocal — operations

Accessor: `client.Api20100401IncomingPhoneNumberLocal` · Source: `src/TwilioSdk/Api/Api20100401IncomingPhoneNumberLocal.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateIncomingPhoneNumberLocal

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateIncomingPhoneNumberLocal(CreateIncomingPhoneNumberLocalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `PhoneNumber`
- **Returns**: `ApiV2010AccountIncomingPhoneNumberIncomingPhoneNumberLocal`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateIncomingPhoneNumberLocalRequest` | `src/TwilioSdk/Requests/Api20100401IncomingPhoneNumberLocal/CreateIncomingPhoneNumberLocalRequest.cs` |
| `SmsFallbackMethod9` | `src/TwilioSdk/Models/Enums/SmsFallbackMethod9.cs` |
| `SmsMethod9` | `src/TwilioSdk/Models/Enums/SmsMethod9.cs` |
| `StatusCallbackMethod10` | `src/TwilioSdk/Models/Enums/StatusCallbackMethod10.cs` |
| `VoiceFallbackMethod9` | `src/TwilioSdk/Models/Enums/VoiceFallbackMethod9.cs` |
| `VoiceMethod9` | `src/TwilioSdk/Models/Enums/VoiceMethod9.cs` |
| `IncomingPhoneNumberLocalEnumEmergencyStatus` | `src/TwilioSdk/Models/Enums/IncomingPhoneNumberLocalEnumEmergencyStatus.cs` |
| `IncomingPhoneNumberLocalEnumVoiceReceiveMode` | `src/TwilioSdk/Models/Enums/IncomingPhoneNumberLocalEnumVoiceReceiveMode.cs` |
| `ApiV2010AccountIncomingPhoneNumberIncomingPhoneNumberLocal` | `src/TwilioSdk/Models/ApiV2010AccountIncomingPhoneNumberIncomingPhoneNumberLocal.cs` |

### ListIncomingPhoneNumberLocal

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListIncomingPhoneNumberLocal(ListIncomingPhoneNumberLocalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Query params (wire ← C#)**: `Beta` ← `Beta`, `FriendlyName` ← `FriendlyName`, `PhoneNumber` ← `PhoneNumber`, `Origin` ← `Origin`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListIncomingPhoneNumberLocalResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListIncomingPhoneNumberLocalRequest` | `src/TwilioSdk/Requests/Api20100401IncomingPhoneNumberLocal/ListIncomingPhoneNumberLocalRequest.cs` |
| `ListIncomingPhoneNumberLocalResponse` | `src/TwilioSdk/Models/ListIncomingPhoneNumberLocalResponse.cs` |


<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401IncomingPhoneNumberMobile — operations

Accessor: `client.Api20100401IncomingPhoneNumberMobile` · Source: `src/TwilioSdk/Api/Api20100401IncomingPhoneNumberMobile.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateIncomingPhoneNumberMobile

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateIncomingPhoneNumberMobile(CreateIncomingPhoneNumberMobileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `PhoneNumber`
- **Returns**: `ApiV2010AccountIncomingPhoneNumberIncomingPhoneNumberMobile`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateIncomingPhoneNumberMobileRequest` | `src/TwilioSdk/Requests/Api20100401IncomingPhoneNumberMobile/CreateIncomingPhoneNumberMobileRequest.cs` |
| `SmsFallbackMethod9` | `src/TwilioSdk/Models/Enums/SmsFallbackMethod9.cs` |
| `SmsMethod9` | `src/TwilioSdk/Models/Enums/SmsMethod9.cs` |
| `StatusCallbackMethod10` | `src/TwilioSdk/Models/Enums/StatusCallbackMethod10.cs` |
| `VoiceFallbackMethod9` | `src/TwilioSdk/Models/Enums/VoiceFallbackMethod9.cs` |
| `VoiceMethod9` | `src/TwilioSdk/Models/Enums/VoiceMethod9.cs` |
| `IncomingPhoneNumberMobileEnumEmergencyStatus` | `src/TwilioSdk/Models/Enums/IncomingPhoneNumberMobileEnumEmergencyStatus.cs` |
| `IncomingPhoneNumberMobileEnumVoiceReceiveMode` | `src/TwilioSdk/Models/Enums/IncomingPhoneNumberMobileEnumVoiceReceiveMode.cs` |
| `ApiV2010AccountIncomingPhoneNumberIncomingPhoneNumberMobile` | `src/TwilioSdk/Models/ApiV2010AccountIncomingPhoneNumberIncomingPhoneNumberMobile.cs` |

### ListIncomingPhoneNumberMobile

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListIncomingPhoneNumberMobile(ListIncomingPhoneNumberMobileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Query params (wire ← C#)**: `Beta` ← `Beta`, `FriendlyName` ← `FriendlyName`, `PhoneNumber` ← `PhoneNumber`, `Origin` ← `Origin`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListIncomingPhoneNumberMobileResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListIncomingPhoneNumberMobileRequest` | `src/TwilioSdk/Requests/Api20100401IncomingPhoneNumberMobile/ListIncomingPhoneNumberMobileRequest.cs` |
| `ListIncomingPhoneNumberMobileResponse` | `src/TwilioSdk/Models/ListIncomingPhoneNumberMobileResponse.cs` |


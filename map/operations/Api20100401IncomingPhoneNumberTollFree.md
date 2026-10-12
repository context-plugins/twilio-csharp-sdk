<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401IncomingPhoneNumberTollFree — operations

Accessor: `client.Api20100401IncomingPhoneNumberTollFree` · Source: `src/TwilioSdk/Api/Api20100401IncomingPhoneNumberTollFree.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateIncomingPhoneNumberTollFree

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateIncomingPhoneNumberTollFree(CreateIncomingPhoneNumberTollFreeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `PhoneNumber`
- **Returns**: `ApiV2010AccountIncomingPhoneNumberIncomingPhoneNumberTollFree`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateIncomingPhoneNumberTollFreeRequest` | `src/TwilioSdk/Requests/Api20100401IncomingPhoneNumberTollFree/CreateIncomingPhoneNumberTollFreeRequest.cs` |
| `SmsFallbackMethod9` | `src/TwilioSdk/Models/Enums/SmsFallbackMethod9.cs` |
| `SmsMethod9` | `src/TwilioSdk/Models/Enums/SmsMethod9.cs` |
| `StatusCallbackMethod10` | `src/TwilioSdk/Models/Enums/StatusCallbackMethod10.cs` |
| `VoiceFallbackMethod9` | `src/TwilioSdk/Models/Enums/VoiceFallbackMethod9.cs` |
| `VoiceMethod9` | `src/TwilioSdk/Models/Enums/VoiceMethod9.cs` |
| `IncomingPhoneNumberTollFreeEnumEmergencyStatus` | `src/TwilioSdk/Models/Enums/IncomingPhoneNumberTollFreeEnumEmergencyStatus.cs` |
| `IncomingPhoneNumberTollFreeEnumVoiceReceiveMode` | `src/TwilioSdk/Models/Enums/IncomingPhoneNumberTollFreeEnumVoiceReceiveMode.cs` |
| `ApiV2010AccountIncomingPhoneNumberIncomingPhoneNumberTollFree` | `src/TwilioSdk/Models/ApiV2010AccountIncomingPhoneNumberIncomingPhoneNumberTollFree.cs` |

### ListIncomingPhoneNumberTollFree

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListIncomingPhoneNumberTollFree(ListIncomingPhoneNumberTollFreeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Query params (wire ← C#)**: `Beta` ← `Beta`, `FriendlyName` ← `FriendlyName`, `PhoneNumber` ← `PhoneNumber`, `Origin` ← `Origin`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListIncomingPhoneNumberTollFreeResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListIncomingPhoneNumberTollFreeRequest` | `src/TwilioSdk/Requests/Api20100401IncomingPhoneNumberTollFree/ListIncomingPhoneNumberTollFreeRequest.cs` |
| `ListIncomingPhoneNumberTollFreeResponse` | `src/TwilioSdk/Models/ListIncomingPhoneNumberTollFreeResponse.cs` |


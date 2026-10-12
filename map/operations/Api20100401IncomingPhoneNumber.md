<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401IncomingPhoneNumber — operations

Accessor: `client.Api20100401IncomingPhoneNumber` · Source: `src/TwilioSdk/Api/Api20100401IncomingPhoneNumber.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateIncomingPhoneNumber

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateIncomingPhoneNumber(CreateIncomingPhoneNumberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Returns**: `ApiV2010AccountIncomingPhoneNumber`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateIncomingPhoneNumberRequest` | `src/TwilioSdk/Requests/Api20100401IncomingPhoneNumber/CreateIncomingPhoneNumberRequest.cs` |
| `SmsFallbackMethod9` | `src/TwilioSdk/Models/Enums/SmsFallbackMethod9.cs` |
| `SmsMethod9` | `src/TwilioSdk/Models/Enums/SmsMethod9.cs` |
| `StatusCallbackMethod10` | `src/TwilioSdk/Models/Enums/StatusCallbackMethod10.cs` |
| `VoiceFallbackMethod9` | `src/TwilioSdk/Models/Enums/VoiceFallbackMethod9.cs` |
| `VoiceMethod9` | `src/TwilioSdk/Models/Enums/VoiceMethod9.cs` |
| `IncomingPhoneNumberEnumEmergencyStatus` | `src/TwilioSdk/Models/Enums/IncomingPhoneNumberEnumEmergencyStatus.cs` |
| `IncomingPhoneNumberEnumVoiceReceiveMode` | `src/TwilioSdk/Models/Enums/IncomingPhoneNumberEnumVoiceReceiveMode.cs` |
| `ApiV2010AccountIncomingPhoneNumber` | `src/TwilioSdk/Models/ApiV2010AccountIncomingPhoneNumber.cs` |

### DeleteIncomingPhoneNumber

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteIncomingPhoneNumber(DeleteIncomingPhoneNumberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteIncomingPhoneNumberRequest` | `src/TwilioSdk/Requests/Api20100401IncomingPhoneNumber/DeleteIncomingPhoneNumberRequest.cs` |

### FetchIncomingPhoneNumber

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchIncomingPhoneNumber(FetchIncomingPhoneNumberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `ApiV2010AccountIncomingPhoneNumber`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchIncomingPhoneNumberRequest` | `src/TwilioSdk/Requests/Api20100401IncomingPhoneNumber/FetchIncomingPhoneNumberRequest.cs` |
| `ApiV2010AccountIncomingPhoneNumber` | `src/TwilioSdk/Models/ApiV2010AccountIncomingPhoneNumber.cs` |

### ListIncomingPhoneNumber

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListIncomingPhoneNumber(ListIncomingPhoneNumberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Query params (wire ← C#)**: `Beta` ← `Beta`, `FriendlyName` ← `FriendlyName`, `PhoneNumber` ← `PhoneNumber`, `Origin` ← `Origin`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListIncomingPhoneNumberResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListIncomingPhoneNumberRequest` | `src/TwilioSdk/Requests/Api20100401IncomingPhoneNumber/ListIncomingPhoneNumberRequest.cs` |
| `ListIncomingPhoneNumberResponse` | `src/TwilioSdk/Models/ListIncomingPhoneNumberResponse.cs` |

### UpdateIncomingPhoneNumber

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateIncomingPhoneNumber(UpdateIncomingPhoneNumberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSidTemplate`, `Sid`
- **Returns**: `ApiV2010AccountIncomingPhoneNumber`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateIncomingPhoneNumberRequest` | `src/TwilioSdk/Requests/Api20100401IncomingPhoneNumber/UpdateIncomingPhoneNumberRequest.cs` |
| `SmsFallbackMethod9` | `src/TwilioSdk/Models/Enums/SmsFallbackMethod9.cs` |
| `SmsMethod9` | `src/TwilioSdk/Models/Enums/SmsMethod9.cs` |
| `StatusCallbackMethod10` | `src/TwilioSdk/Models/Enums/StatusCallbackMethod10.cs` |
| `VoiceFallbackMethod9` | `src/TwilioSdk/Models/Enums/VoiceFallbackMethod9.cs` |
| `VoiceMethod9` | `src/TwilioSdk/Models/Enums/VoiceMethod9.cs` |
| `IncomingPhoneNumberEnumEmergencyStatus` | `src/TwilioSdk/Models/Enums/IncomingPhoneNumberEnumEmergencyStatus.cs` |
| `IncomingPhoneNumberEnumVoiceReceiveMode` | `src/TwilioSdk/Models/Enums/IncomingPhoneNumberEnumVoiceReceiveMode.cs` |
| `ApiV2010AccountIncomingPhoneNumber` | `src/TwilioSdk/Models/ApiV2010AccountIncomingPhoneNumber.cs` |


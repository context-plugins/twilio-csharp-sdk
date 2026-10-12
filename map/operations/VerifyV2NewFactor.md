<!-- Generated file — do not edit; regenerated with the SDK. -->

# VerifyV2NewFactor — operations

Accessor: `client.VerifyV2NewFactor` · Source: `src/TwilioSdk/Api/VerifyV2NewFactor.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateNewFactor

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateNewFactor(CreateNewFactorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Identity`, `FriendlyName`, `FactorType`
- **Returns**: `VerifyV2ServiceEntityNewFactor`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateNewFactorRequest` | `src/TwilioSdk/Requests/VerifyV2NewFactor/CreateNewFactorRequest.cs` |
| `NewFactorEnumFactorTypes` | `src/TwilioSdk/Models/Enums/NewFactorEnumFactorTypes.cs` |
| `NewFactorEnumNotificationPlatforms` | `src/TwilioSdk/Models/Enums/NewFactorEnumNotificationPlatforms.cs` |
| `NewFactorEnumTotpAlgorithms` | `src/TwilioSdk/Models/Enums/NewFactorEnumTotpAlgorithms.cs` |
| `VerifyV2ServiceEntityNewFactor` | `src/TwilioSdk/Models/VerifyV2ServiceEntityNewFactor.cs` |

### CreateNewFactorPasskey

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateNewFactorPasskey(CreateNewFactorPasskeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Body`
- **Returns**: `V2ServicesPasskeysFactorsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateNewFactorPasskeyRequest` | `src/TwilioSdk/Requests/VerifyV2NewFactor/CreateNewFactorPasskeyRequest.cs` |
| `CreateNewPasskeysFactorRequest` | `src/TwilioSdk/Models/CreateNewPasskeysFactorRequest.cs` |
| `V2ServicesPasskeysFactorsResponse` | `src/TwilioSdk/Models/V2ServicesPasskeysFactorsResponse.cs` |


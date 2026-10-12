<!-- Generated file — do not edit; regenerated with the SDK. -->

# VerifyV2AccessToken — operations

Accessor: `client.VerifyV2AccessToken` · Source: `src/TwilioSdk/Api/VerifyV2AccessToken.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAccessToken

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateAccessToken(CreateAccessTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Identity`, `FactorType`
- **Returns**: `VerifyV2ServiceAccessToken`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateAccessTokenRequest` | `src/TwilioSdk/Requests/VerifyV2AccessToken/CreateAccessTokenRequest.cs` |
| `AccessTokenEnumFactorTypes` | `src/TwilioSdk/Models/Enums/AccessTokenEnumFactorTypes.cs` |
| `VerifyV2ServiceAccessToken` | `src/TwilioSdk/Models/VerifyV2ServiceAccessToken.cs` |

### FetchAccessToken

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchAccessToken(FetchAccessTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `VerifyV2ServiceAccessToken`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchAccessTokenRequest` | `src/TwilioSdk/Requests/VerifyV2AccessToken/FetchAccessTokenRequest.cs` |
| `VerifyV2ServiceAccessToken` | `src/TwilioSdk/Models/VerifyV2ServiceAccessToken.cs` |


<!-- Generated file — do not edit; regenerated with the SDK. -->

# VerifyV2VerificationCheck — operations

Accessor: `client.VerifyV2VerificationCheck` · Source: `src/TwilioSdk/Api/VerifyV2VerificationCheck.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateVerificationCheck

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateVerificationCheck(CreateVerificationCheckRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`
- **Returns**: `VerifyV2ServiceVerificationCheck`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateVerificationCheckRequest` | `src/TwilioSdk/Requests/VerifyV2VerificationCheck/CreateVerificationCheckRequest.cs` |
| `VerifyV2ServiceVerificationCheck` | `src/TwilioSdk/Models/VerifyV2ServiceVerificationCheck.cs` |


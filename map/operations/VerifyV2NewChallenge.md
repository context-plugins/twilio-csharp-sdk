<!-- Generated file — do not edit; regenerated with the SDK. -->

# VerifyV2NewChallenge — operations

Accessor: `client.VerifyV2NewChallenge` · Source: `src/TwilioSdk/Api/VerifyV2NewChallenge.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateChallengePasskeys

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateChallengePasskeys(CreateChallengePasskeysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Body`
- **Returns**: `V2ServicesPasskeysChallengesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateChallengePasskeysRequest` | `src/TwilioSdk/Requests/VerifyV2NewChallenge/CreateChallengePasskeysRequest.cs` |
| `CreatePasskeysChallengeRequest` | `src/TwilioSdk/Models/CreatePasskeysChallengeRequest.cs` |
| `V2ServicesPasskeysChallengesResponse` | `src/TwilioSdk/Models/V2ServicesPasskeysChallengesResponse.cs` |


<!-- Generated file — do not edit; regenerated with the SDK. -->

# VerifyV2Challenge — operations

Accessor: `client.VerifyV2Challenge` · Source: `src/TwilioSdk/Api/VerifyV2Challenge.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateChallenge

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateChallenge(CreateChallengeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Identity`, `FactorSid`
- **Returns**: `VerifyV2ServiceEntityChallenge`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateChallengeRequest` | `src/TwilioSdk/Requests/VerifyV2Challenge/CreateChallengeRequest.cs` |
| `VerifyV2ServiceEntityChallenge` | `src/TwilioSdk/Models/VerifyV2ServiceEntityChallenge.cs` |

### FetchChallenge

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchChallenge(FetchChallengeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Identity`, `Sid`
- **Returns**: `VerifyV2ServiceEntityChallenge`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchChallengeRequest` | `src/TwilioSdk/Requests/VerifyV2Challenge/FetchChallengeRequest.cs` |
| `VerifyV2ServiceEntityChallenge` | `src/TwilioSdk/Models/VerifyV2ServiceEntityChallenge.cs` |

### ListChallenge

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListChallenge(ListChallengeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Identity`
- **Query params (wire ← C#)**: `FactorSid` ← `FactorSid`, `Status` ← `Status`, `Order` ← `Order`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListChallengeResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListChallengeRequest` | `src/TwilioSdk/Requests/VerifyV2Challenge/ListChallengeRequest.cs` |
| `ChallengeEnumChallengeStatuses` | `src/TwilioSdk/Models/Enums/ChallengeEnumChallengeStatuses.cs` |
| `ChallengeEnumListOrders` | `src/TwilioSdk/Models/Enums/ChallengeEnumListOrders.cs` |
| `ListChallengeResponse` | `src/TwilioSdk/Models/ListChallengeResponse.cs` |

### UpdateChallenge

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateChallenge(UpdateChallengeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Identity`, `Sid`
- **Returns**: `VerifyV2ServiceEntityChallenge`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateChallengeRequest` | `src/TwilioSdk/Requests/VerifyV2Challenge/UpdateChallengeRequest.cs` |
| `VerifyV2ServiceEntityChallenge` | `src/TwilioSdk/Models/VerifyV2ServiceEntityChallenge.cs` |


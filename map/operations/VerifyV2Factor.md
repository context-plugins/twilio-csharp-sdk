<!-- Generated file — do not edit; regenerated with the SDK. -->

# VerifyV2Factor — operations

Accessor: `client.VerifyV2Factor` · Source: `src/TwilioSdk/Api/VerifyV2Factor.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteFactor

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteFactor(DeleteFactorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Identity`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteFactorRequest` | `src/TwilioSdk/Requests/VerifyV2Factor/DeleteFactorRequest.cs` |

### FetchFactor

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchFactor(FetchFactorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Identity`, `Sid`
- **Returns**: `VerifyV2ServiceEntityFactor`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchFactorRequest` | `src/TwilioSdk/Requests/VerifyV2Factor/FetchFactorRequest.cs` |
| `VerifyV2ServiceEntityFactor` | `src/TwilioSdk/Models/VerifyV2ServiceEntityFactor.cs` |

### ListFactor

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListFactor(ListFactorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Identity`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListFactorResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListFactorRequest` | `src/TwilioSdk/Requests/VerifyV2Factor/ListFactorRequest.cs` |
| `ListFactorResponse` | `src/TwilioSdk/Models/ListFactorResponse.cs` |

### UpdateFactor

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateFactor(UpdateFactorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Identity`, `Sid`
- **Returns**: `VerifyV2ServiceEntityFactor`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateFactorRequest` | `src/TwilioSdk/Requests/VerifyV2Factor/UpdateFactorRequest.cs` |
| `FactorEnumTotpAlgorithms` | `src/TwilioSdk/Models/Enums/FactorEnumTotpAlgorithms.cs` |
| `VerifyV2ServiceEntityFactor` | `src/TwilioSdk/Models/VerifyV2ServiceEntityFactor.cs` |


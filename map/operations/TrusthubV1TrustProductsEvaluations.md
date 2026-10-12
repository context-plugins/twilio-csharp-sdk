<!-- Generated file — do not edit; regenerated with the SDK. -->

# TrusthubV1TrustProductsEvaluations — operations

Accessor: `client.TrusthubV1TrustProductsEvaluations` · Source: `src/TwilioSdk/Api/TrusthubV1TrustProductsEvaluations.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTrustProductEvaluation

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateTrustProductEvaluation(CreateTrustProductEvaluationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TrustProductSid`, `PolicySid`
- **Returns**: `TrusthubV1TrustProductTrustProductEvaluation`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateTrustProductEvaluationRequest` | `src/TwilioSdk/Requests/TrusthubV1TrustProductsEvaluations/CreateTrustProductEvaluationRequest.cs` |
| `TrusthubV1TrustProductTrustProductEvaluation` | `src/TwilioSdk/Models/TrusthubV1TrustProductTrustProductEvaluation.cs` |

### FetchTrustProductEvaluation

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchTrustProductEvaluation(FetchTrustProductEvaluationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TrustProductSid`, `Sid`
- **Returns**: `TrusthubV1TrustProductTrustProductEvaluation`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchTrustProductEvaluationRequest` | `src/TwilioSdk/Requests/TrusthubV1TrustProductsEvaluations/FetchTrustProductEvaluationRequest.cs` |
| `TrusthubV1TrustProductTrustProductEvaluation` | `src/TwilioSdk/Models/TrusthubV1TrustProductTrustProductEvaluation.cs` |

### ListTrustProductEvaluation

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListTrustProductEvaluation(ListTrustProductEvaluationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TrustProductSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListTrustProductEvaluationResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListTrustProductEvaluationRequest` | `src/TwilioSdk/Requests/TrusthubV1TrustProductsEvaluations/ListTrustProductEvaluationRequest.cs` |
| `ListTrustProductEvaluationResponse` | `src/TwilioSdk/Models/ListTrustProductEvaluationResponse.cs` |


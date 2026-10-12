<!-- Generated file — do not edit; regenerated with the SDK. -->

# NumbersV2Evaluation — operations

Accessor: `client.NumbersV2Evaluation` · Source: `src/TwilioSdk/Api/NumbersV2Evaluation.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEvaluation

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateEvaluation(CreateEvaluationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BundleSid`
- **Returns**: `NumbersV2RegulatoryComplianceBundleEvaluation`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateEvaluationRequest` | `src/TwilioSdk/Requests/NumbersV2Evaluation/CreateEvaluationRequest.cs` |
| `NumbersV2RegulatoryComplianceBundleEvaluation` | `src/TwilioSdk/Models/NumbersV2RegulatoryComplianceBundleEvaluation.cs` |

### FetchEvaluation

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchEvaluation(FetchEvaluationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BundleSid`, `Sid`
- **Returns**: `NumbersV2RegulatoryComplianceBundleEvaluation`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchEvaluationRequest` | `src/TwilioSdk/Requests/NumbersV2Evaluation/FetchEvaluationRequest.cs` |
| `NumbersV2RegulatoryComplianceBundleEvaluation` | `src/TwilioSdk/Models/NumbersV2RegulatoryComplianceBundleEvaluation.cs` |

### ListEvaluation

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListEvaluation(ListEvaluationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BundleSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListEvaluationResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListEvaluationRequest` | `src/TwilioSdk/Requests/NumbersV2Evaluation/ListEvaluationRequest.cs` |
| `ListEvaluationResponse` | `src/TwilioSdk/Models/ListEvaluationResponse.cs` |


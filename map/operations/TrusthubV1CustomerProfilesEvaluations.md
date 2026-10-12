<!-- Generated file — do not edit; regenerated with the SDK. -->

# TrusthubV1CustomerProfilesEvaluations — operations

Accessor: `client.TrusthubV1CustomerProfilesEvaluations` · Source: `src/TwilioSdk/Api/TrusthubV1CustomerProfilesEvaluations.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCustomerProfileEvaluation

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateCustomerProfileEvaluation(CreateCustomerProfileEvaluationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CustomerProfileSid`, `PolicySid`
- **Returns**: `TrusthubV1CustomerProfileCustomerProfileEvaluation`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateCustomerProfileEvaluationRequest` | `src/TwilioSdk/Requests/TrusthubV1CustomerProfilesEvaluations/CreateCustomerProfileEvaluationRequest.cs` |
| `TrusthubV1CustomerProfileCustomerProfileEvaluation` | `src/TwilioSdk/Models/TrusthubV1CustomerProfileCustomerProfileEvaluation.cs` |

### FetchCustomerProfileEvaluation

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchCustomerProfileEvaluation(FetchCustomerProfileEvaluationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CustomerProfileSid`, `Sid`
- **Returns**: `TrusthubV1CustomerProfileCustomerProfileEvaluation`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchCustomerProfileEvaluationRequest` | `src/TwilioSdk/Requests/TrusthubV1CustomerProfilesEvaluations/FetchCustomerProfileEvaluationRequest.cs` |
| `TrusthubV1CustomerProfileCustomerProfileEvaluation` | `src/TwilioSdk/Models/TrusthubV1CustomerProfileCustomerProfileEvaluation.cs` |

### ListCustomerProfileEvaluation

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListCustomerProfileEvaluation(ListCustomerProfileEvaluationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CustomerProfileSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListCustomerProfileEvaluationResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListCustomerProfileEvaluationRequest` | `src/TwilioSdk/Requests/TrusthubV1CustomerProfilesEvaluations/ListCustomerProfileEvaluationRequest.cs` |
| `ListCustomerProfileEvaluationResponse` | `src/TwilioSdk/Models/ListCustomerProfileEvaluationResponse.cs` |


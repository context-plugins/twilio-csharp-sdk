<!-- Generated file — do not edit; regenerated with the SDK. -->

# TrusthubV1PoliciesApi — operations

Accessor: `client.TrusthubV1PoliciesApi` · Source: `src/TwilioSdk/Api/TrusthubV1PoliciesApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchPolicies

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchPolicies(FetchPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `TrusthubV1Policies`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchPoliciesRequest` | `src/TwilioSdk/Requests/TrusthubV1PoliciesApi/FetchPoliciesRequest.cs` |
| `TrusthubV1Policies` | `src/TwilioSdk/Models/TrusthubV1Policies.cs` |

### ListPolicies

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListPolicies(ListPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListPoliciesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListPoliciesRequest` | `src/TwilioSdk/Requests/TrusthubV1PoliciesApi/ListPoliciesRequest.cs` |
| `ListPoliciesResponse` | `src/TwilioSdk/Models/ListPoliciesResponse.cs` |


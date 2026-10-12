<!-- Generated file — do not edit; regenerated with the SDK. -->

# NumbersV2EndUserType — operations

Accessor: `client.NumbersV2EndUserType` · Source: `src/TwilioSdk/Api/NumbersV2EndUserType.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchEndUserType

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchEndUserType(FetchEndUserTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `NumbersV2RegulatoryComplianceEndUserType`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchEndUserTypeRequest` | `src/TwilioSdk/Requests/NumbersV2EndUserType/FetchEndUserTypeRequest.cs` |
| `NumbersV2RegulatoryComplianceEndUserType` | `src/TwilioSdk/Models/NumbersV2RegulatoryComplianceEndUserType.cs` |

### ListEndUserType

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListEndUserType(ListEndUserTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListEndUserTypeResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListEndUserTypeRequest` | `src/TwilioSdk/Requests/NumbersV2EndUserType/ListEndUserTypeRequest.cs` |
| `ListEndUserTypeResponse` | `src/TwilioSdk/Models/ListEndUserTypeResponse.cs` |


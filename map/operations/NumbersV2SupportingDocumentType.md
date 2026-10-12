<!-- Generated file — do not edit; regenerated with the SDK. -->

# NumbersV2SupportingDocumentType — operations

Accessor: `client.NumbersV2SupportingDocumentType` · Source: `src/TwilioSdk/Api/NumbersV2SupportingDocumentType.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchSupportingDocumentType

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchSupportingDocumentType(FetchSupportingDocumentTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `NumbersV2RegulatoryComplianceSupportingDocumentType`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchSupportingDocumentTypeRequest` | `src/TwilioSdk/Requests/NumbersV2SupportingDocumentType/FetchSupportingDocumentTypeRequest.cs` |
| `NumbersV2RegulatoryComplianceSupportingDocumentType` | `src/TwilioSdk/Models/NumbersV2RegulatoryComplianceSupportingDocumentType.cs` |

### ListSupportingDocumentType

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListSupportingDocumentType(ListSupportingDocumentTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListSupportingDocumentTypeResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListSupportingDocumentTypeRequest` | `src/TwilioSdk/Requests/NumbersV2SupportingDocumentType/ListSupportingDocumentTypeRequest.cs` |
| `ListSupportingDocumentTypeResponse` | `src/TwilioSdk/Models/ListSupportingDocumentTypeResponse.cs` |


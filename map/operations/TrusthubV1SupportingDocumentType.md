<!-- Generated file — do not edit; regenerated with the SDK. -->

# TrusthubV1SupportingDocumentType — operations

Accessor: `client.TrusthubV1SupportingDocumentType` · Source: `src/TwilioSdk/Api/TrusthubV1SupportingDocumentType.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchSupportingDocumentType2

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchSupportingDocumentType2(FetchSupportingDocumentType2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `NumbersV2RegulatoryComplianceEndUserType`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchSupportingDocumentType2Request` | `src/TwilioSdk/Requests/TrusthubV1SupportingDocumentType/FetchSupportingDocumentType2Request.cs` |
| `NumbersV2RegulatoryComplianceEndUserType` | `src/TwilioSdk/Models/NumbersV2RegulatoryComplianceEndUserType.cs` |

### ListSupportingDocumentType2

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListSupportingDocumentType2(ListSupportingDocumentType2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListSupportingDocumentTypeResponse1`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListSupportingDocumentType2Request` | `src/TwilioSdk/Requests/TrusthubV1SupportingDocumentType/ListSupportingDocumentType2Request.cs` |
| `ListSupportingDocumentTypeResponse1` | `src/TwilioSdk/Models/ListSupportingDocumentTypeResponse1.cs` |


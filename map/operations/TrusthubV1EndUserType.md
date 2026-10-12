<!-- Generated file — do not edit; regenerated with the SDK. -->

# TrusthubV1EndUserType — operations

Accessor: `client.TrusthubV1EndUserType` · Source: `src/TwilioSdk/Api/TrusthubV1EndUserType.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchEndUserType2

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchEndUserType2(FetchEndUserType2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `NumbersV2RegulatoryComplianceEndUserType`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchEndUserType2Request` | `src/TwilioSdk/Requests/TrusthubV1EndUserType/FetchEndUserType2Request.cs` |
| `NumbersV2RegulatoryComplianceEndUserType` | `src/TwilioSdk/Models/NumbersV2RegulatoryComplianceEndUserType.cs` |

### ListEndUserType2

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListEndUserType2(ListEndUserType2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListEndUserTypeResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListEndUserType2Request` | `src/TwilioSdk/Requests/TrusthubV1EndUserType/ListEndUserType2Request.cs` |
| `ListEndUserTypeResponse` | `src/TwilioSdk/Models/ListEndUserTypeResponse.cs` |


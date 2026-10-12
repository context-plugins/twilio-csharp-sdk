<!-- Generated file — do not edit; regenerated with the SDK. -->

# NumbersV2BundleCopy — operations

Accessor: `client.NumbersV2BundleCopy` · Source: `src/TwilioSdk/Api/NumbersV2BundleCopy.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateBundleCopy

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateBundleCopy(CreateBundleCopyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BundleSid`
- **Returns**: `NumbersV2RegulatoryComplianceBundleBundleCopy`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateBundleCopyRequest` | `src/TwilioSdk/Requests/NumbersV2BundleCopy/CreateBundleCopyRequest.cs` |
| `NumbersV2RegulatoryComplianceBundleBundleCopy` | `src/TwilioSdk/Models/NumbersV2RegulatoryComplianceBundleBundleCopy.cs` |

### ListBundleCopy

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListBundleCopy(ListBundleCopyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BundleSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListBundleCopyResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListBundleCopyRequest` | `src/TwilioSdk/Requests/NumbersV2BundleCopy/ListBundleCopyRequest.cs` |
| `ListBundleCopyResponse` | `src/TwilioSdk/Models/ListBundleCopyResponse.cs` |


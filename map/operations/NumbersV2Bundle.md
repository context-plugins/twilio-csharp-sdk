<!-- Generated file — do not edit; regenerated with the SDK. -->

# NumbersV2Bundle — operations

Accessor: `client.NumbersV2Bundle` · Source: `src/TwilioSdk/Api/NumbersV2Bundle.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateBundle

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateBundle(CreateBundleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FriendlyName`, `Email`
- **Returns**: `NumbersV2RegulatoryComplianceBundle`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateBundleRequest` | `src/TwilioSdk/Requests/NumbersV2Bundle/CreateBundleRequest.cs` |
| `BundleEnumEndUserType` | `src/TwilioSdk/Models/Enums/BundleEnumEndUserType.cs` |
| `NumbersV2RegulatoryComplianceBundle` | `src/TwilioSdk/Models/NumbersV2RegulatoryComplianceBundle.cs` |

### DeleteBundle

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteBundle(DeleteBundleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteBundleRequest` | `src/TwilioSdk/Requests/NumbersV2Bundle/DeleteBundleRequest.cs` |

### FetchBundle

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchBundle(FetchBundleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `NumbersV2RegulatoryComplianceBundle`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchBundleRequest` | `src/TwilioSdk/Requests/NumbersV2Bundle/FetchBundleRequest.cs` |
| `NumbersV2RegulatoryComplianceBundle` | `src/TwilioSdk/Models/NumbersV2RegulatoryComplianceBundle.cs` |

### ListBundle

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListBundle(ListBundleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `Status` ← `Status`, `BundleSids` ← `BundleSids`, `FriendlyName` ← `FriendlyName`, `RegulationSid` ← `RegulationSid`, `IsoCountry` ← `IsoCountry`, `NumberType` ← `NumberType`, `EndUserType` ← `EndUserType`, `HasValidUntilDate` ← `HasValidUntilDate`, `SortBy` ← `SortBy`, `SortDirection` ← `SortDirection`, `ValidUntilDate` ← `ValidUntilDate`, `ValidUntilDate<` ← `ValidUntilDateQuery`, `ValidUntilDate>` ← `ValidUntilDateQueryQuery`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListBundleResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListBundleRequest` | `src/TwilioSdk/Requests/NumbersV2Bundle/ListBundleRequest.cs` |
| `BundleEnumStatus` | `src/TwilioSdk/Models/Enums/BundleEnumStatus.cs` |
| `BundleEnumEndUserType` | `src/TwilioSdk/Models/Enums/BundleEnumEndUserType.cs` |
| `BundleEnumSortBy` | `src/TwilioSdk/Models/Enums/BundleEnumSortBy.cs` |
| `BundleEnumSortDirection` | `src/TwilioSdk/Models/Enums/BundleEnumSortDirection.cs` |
| `ListBundleResponse` | `src/TwilioSdk/Models/ListBundleResponse.cs` |

### UpdateBundle

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateBundle(UpdateBundleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `NumbersV2RegulatoryComplianceBundle`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateBundleRequest` | `src/TwilioSdk/Requests/NumbersV2Bundle/UpdateBundleRequest.cs` |
| `BundleEnumStatus` | `src/TwilioSdk/Models/Enums/BundleEnumStatus.cs` |
| `NumbersV2RegulatoryComplianceBundle` | `src/TwilioSdk/Models/NumbersV2RegulatoryComplianceBundle.cs` |


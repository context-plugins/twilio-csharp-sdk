<!-- Generated file — do not edit; regenerated with the SDK. -->

# NumbersV1BulkEligibilityApi — operations

Accessor: `client.NumbersV1BulkEligibilityApi` · Source: `src/TwilioSdk/Api/NumbersV1BulkEligibilityApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateBulkEligibility

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateBulkEligibility(CreateBulkEligibilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `NumbersV1BulkEligibility`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateBulkEligibilityRequest` | `src/TwilioSdk/Requests/NumbersV1BulkEligibilityApi/CreateBulkEligibilityRequest.cs` |
| `NumbersV1BulkEligibility` | `src/TwilioSdk/Models/NumbersV1BulkEligibility.cs` |

### FetchBulkEligibility

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchBulkEligibility(FetchBulkEligibilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RequestId`
- **Returns**: `NumbersV1BulkEligibility`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchBulkEligibilityRequest` | `src/TwilioSdk/Requests/NumbersV1BulkEligibilityApi/FetchBulkEligibilityRequest.cs` |
| `NumbersV1BulkEligibility` | `src/TwilioSdk/Models/NumbersV1BulkEligibility.cs` |


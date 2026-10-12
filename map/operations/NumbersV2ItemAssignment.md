<!-- Generated file — do not edit; regenerated with the SDK. -->

# NumbersV2ItemAssignment — operations

Accessor: `client.NumbersV2ItemAssignment` · Source: `src/TwilioSdk/Api/NumbersV2ItemAssignment.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateItemAssignment

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateItemAssignment(CreateItemAssignmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BundleSid`, `ObjectSid`
- **Returns**: `NumbersV2RegulatoryComplianceBundleItemAssignment`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateItemAssignmentRequest` | `src/TwilioSdk/Requests/NumbersV2ItemAssignment/CreateItemAssignmentRequest.cs` |
| `NumbersV2RegulatoryComplianceBundleItemAssignment` | `src/TwilioSdk/Models/NumbersV2RegulatoryComplianceBundleItemAssignment.cs` |

### DeleteItemAssignment

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteItemAssignment(DeleteItemAssignmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BundleSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteItemAssignmentRequest` | `src/TwilioSdk/Requests/NumbersV2ItemAssignment/DeleteItemAssignmentRequest.cs` |

### FetchItemAssignment

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchItemAssignment(FetchItemAssignmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BundleSid`, `Sid`
- **Returns**: `NumbersV2RegulatoryComplianceBundleItemAssignment`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchItemAssignmentRequest` | `src/TwilioSdk/Requests/NumbersV2ItemAssignment/FetchItemAssignmentRequest.cs` |
| `NumbersV2RegulatoryComplianceBundleItemAssignment` | `src/TwilioSdk/Models/NumbersV2RegulatoryComplianceBundleItemAssignment.cs` |

### ListItemAssignment

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListItemAssignment(ListItemAssignmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BundleSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListItemAssignmentResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListItemAssignmentRequest` | `src/TwilioSdk/Requests/NumbersV2ItemAssignment/ListItemAssignmentRequest.cs` |
| `ListItemAssignmentResponse` | `src/TwilioSdk/Models/ListItemAssignmentResponse.cs` |


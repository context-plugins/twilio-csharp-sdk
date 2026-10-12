<!-- Generated file — do not edit; regenerated with the SDK. -->

# NumbersV2ReplaceItems — operations

Accessor: `client.NumbersV2ReplaceItems` · Source: `src/TwilioSdk/Api/NumbersV2ReplaceItems.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateReplaceItems

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateReplaceItems(CreateReplaceItemsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BundleSid`, `FromBundleSid`
- **Returns**: `NumbersV2RegulatoryComplianceBundleReplaceItems`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateReplaceItemsRequest` | `src/TwilioSdk/Requests/NumbersV2ReplaceItems/CreateReplaceItemsRequest.cs` |
| `NumbersV2RegulatoryComplianceBundleReplaceItems` | `src/TwilioSdk/Models/NumbersV2RegulatoryComplianceBundleReplaceItems.cs` |


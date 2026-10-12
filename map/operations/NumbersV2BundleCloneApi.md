<!-- Generated file — do not edit; regenerated with the SDK. -->

# NumbersV2BundleCloneApi — operations

Accessor: `client.NumbersV2BundleCloneApi` · Source: `src/TwilioSdk/Api/NumbersV2BundleCloneApi.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateBundleClone

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateBundleClone(CreateBundleCloneRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BundleSid`, `TargetAccountSid`
- **Returns**: `NumbersV2BundleClone`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateBundleCloneRequest` | `src/TwilioSdk/Requests/NumbersV2BundleCloneApi/CreateBundleCloneRequest.cs` |
| `NumbersV2BundleClone` | `src/TwilioSdk/Models/NumbersV2BundleClone.cs` |


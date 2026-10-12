<!-- Generated file — do not edit; regenerated with the SDK. -->

# Contentv1ApprovalFetch — operations

Accessor: `client.Contentv1ApprovalFetch` · Source: `src/TwilioSdk/Api/Contentv1ApprovalFetch.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchApprovalFetch

- **Server group**: `Default2`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchApprovalFetch(FetchApprovalFetchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `ContentV1ContentApprovalFetch`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchApprovalFetchRequest` | `src/TwilioSdk/Requests/Contentv1ApprovalFetch/FetchApprovalFetchRequest.cs` |
| `ContentV1ContentApprovalFetch` | `src/TwilioSdk/Models/ContentV1ContentApprovalFetch.cs` |


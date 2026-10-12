<!-- Generated file — do not edit; regenerated with the SDK. -->

# Contentv1ContentAndApprovalsApi — operations

Accessor: `client.Contentv1ContentAndApprovalsApi` · Source: `src/TwilioSdk/Api/Contentv1ContentAndApprovalsApi.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListContentAndApprovals

- **Server group**: `Default2`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListContentAndApprovals(ListContentAndApprovalsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListContentAndApprovalsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListContentAndApprovalsRequest` | `src/TwilioSdk/Requests/Contentv1ContentAndApprovalsApi/ListContentAndApprovalsRequest.cs` |
| `ListContentAndApprovalsResponse` | `src/TwilioSdk/Models/ListContentAndApprovalsResponse.cs` |


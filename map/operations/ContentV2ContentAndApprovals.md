<!-- Generated file — do not edit; regenerated with the SDK. -->

# ContentV2ContentAndApprovals — operations

Accessor: `client.ContentV2ContentAndApprovals` · Source: `src/TwilioSdk/Api/ContentV2ContentAndApprovals.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListContentAndApprovals2

- **Server group**: `Default2`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListContentAndApprovals2(ListContentAndApprovals2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`, `SortByDate` ← `SortByDate`, `SortByContentName` ← `SortByContentName`, `DateCreatedAfter` ← `DateCreatedAfter`, `DateCreatedBefore` ← `DateCreatedBefore`, `ContentName` ← `ContentName`, `Content` ← `Content`, `Language` ← `Language`, `ContentType` ← `ContentType`, `ChannelEligibility` ← `ChannelEligibility`
- **Returns**: `ListContentAndApprovalsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListContentAndApprovals2Request` | `src/TwilioSdk/Requests/ContentV2ContentAndApprovals/ListContentAndApprovals2Request.cs` |
| `ListContentAndApprovalsResponse` | `src/TwilioSdk/Models/ListContentAndApprovalsResponse.cs` |


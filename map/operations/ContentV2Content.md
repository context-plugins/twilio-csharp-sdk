<!-- Generated file — do not edit; regenerated with the SDK. -->

# ContentV2Content — operations

Accessor: `client.ContentV2Content` · Source: `src/TwilioSdk/Api/ContentV2Content.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListContent2

- **Server group**: `Default2`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListContent2(ListContent2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`, `SortByDate` ← `SortByDate`, `SortByContentName` ← `SortByContentName`, `DateCreatedAfter` ← `DateCreatedAfter`, `DateCreatedBefore` ← `DateCreatedBefore`, `ContentName` ← `ContentName`, `Content` ← `Content`, `Language` ← `Language`, `ContentType` ← `ContentType`, `ChannelEligibility` ← `ChannelEligibility`
- **Returns**: `ListContentResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListContent2Request` | `src/TwilioSdk/Requests/ContentV2Content/ListContent2Request.cs` |
| `ListContentResponse` | `src/TwilioSdk/Models/ListContentResponse.cs` |


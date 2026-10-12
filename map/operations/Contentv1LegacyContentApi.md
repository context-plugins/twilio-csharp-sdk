<!-- Generated file — do not edit; regenerated with the SDK. -->

# Contentv1LegacyContentApi — operations

Accessor: `client.Contentv1LegacyContentApi` · Source: `src/TwilioSdk/Api/Contentv1LegacyContentApi.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListLegacyContent

- **Server group**: `Default2`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListLegacyContent(ListLegacyContentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListLegacyContentResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListLegacyContentRequest` | `src/TwilioSdk/Requests/Contentv1LegacyContentApi/ListLegacyContentRequest.cs` |
| `ListLegacyContentResponse` | `src/TwilioSdk/Models/ListLegacyContentResponse.cs` |


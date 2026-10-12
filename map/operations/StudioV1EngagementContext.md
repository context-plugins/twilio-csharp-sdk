<!-- Generated file — do not edit; regenerated with the SDK. -->

# StudioV1EngagementContext — operations

Accessor: `client.StudioV1EngagementContext` · Source: `src/TwilioSdk/Api/StudioV1EngagementContext.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchEngagementContext

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchEngagementContext(FetchEngagementContextRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowSid`, `EngagementSid`
- **Returns**: `StudioV1FlowEngagementEngagementContext`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchEngagementContextRequest` | `src/TwilioSdk/Requests/StudioV1EngagementContext/FetchEngagementContextRequest.cs` |
| `StudioV1FlowEngagementEngagementContext` | `src/TwilioSdk/Models/StudioV1FlowEngagementEngagementContext.cs` |


<!-- Generated file — do not edit; regenerated with the SDK. -->

# FlexV1InteractionChannelInvite — operations

Accessor: `client.FlexV1InteractionChannelInvite` · Source: `src/TwilioSdk/Api/FlexV1InteractionChannelInvite.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateInteractionChannelInvite

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateInteractionChannelInvite(CreateInteractionChannelInviteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InteractionSid`, `ChannelSid`, `Routing`
- **Returns**: `FlexV1InteractionInteractionChannelInteractionChannelInvite`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateInteractionChannelInviteRequest` | `src/TwilioSdk/Requests/FlexV1InteractionChannelInvite/CreateInteractionChannelInviteRequest.cs` |
| `FlexV1InteractionInteractionChannelInteractionChannelInvite` | `src/TwilioSdk/Models/FlexV1InteractionInteractionChannelInteractionChannelInvite.cs` |

### ListInteractionChannelInvite

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListInteractionChannelInvite(ListInteractionChannelInviteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InteractionSid`, `ChannelSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListInteractionChannelInviteResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListInteractionChannelInviteRequest` | `src/TwilioSdk/Requests/FlexV1InteractionChannelInvite/ListInteractionChannelInviteRequest.cs` |
| `ListInteractionChannelInviteResponse` | `src/TwilioSdk/Models/ListInteractionChannelInviteResponse.cs` |


<!-- Generated file — do not edit; regenerated with the SDK. -->

# FlexV1InteractionChannel — operations

Accessor: `client.FlexV1InteractionChannel` · Source: `src/TwilioSdk/Api/FlexV1InteractionChannel.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchInteractionChannel

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchInteractionChannel(FetchInteractionChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InteractionSid`, `Sid`
- **Returns**: `FlexV1InteractionInteractionChannel`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchInteractionChannelRequest` | `src/TwilioSdk/Requests/FlexV1InteractionChannel/FetchInteractionChannelRequest.cs` |
| `FlexV1InteractionInteractionChannel` | `src/TwilioSdk/Models/FlexV1InteractionInteractionChannel.cs` |

### ListInteractionChannel

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListInteractionChannel(ListInteractionChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InteractionSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListInteractionChannelResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListInteractionChannelRequest` | `src/TwilioSdk/Requests/FlexV1InteractionChannel/ListInteractionChannelRequest.cs` |
| `ListInteractionChannelResponse` | `src/TwilioSdk/Models/ListInteractionChannelResponse.cs` |

### UpdateInteractionChannel

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateInteractionChannel(UpdateInteractionChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InteractionSid`, `Sid`, `Status`
- **Returns**: `FlexV1InteractionInteractionChannel`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateInteractionChannelRequest` | `src/TwilioSdk/Requests/FlexV1InteractionChannel/UpdateInteractionChannelRequest.cs` |
| `InteractionChannelEnumUpdateChannelStatus` | `src/TwilioSdk/Models/Enums/InteractionChannelEnumUpdateChannelStatus.cs` |
| `FlexV1InteractionInteractionChannel` | `src/TwilioSdk/Models/FlexV1InteractionInteractionChannel.cs` |


<!-- Generated file — do not edit; regenerated with the SDK. -->

# FlexV1InteractionTransfer — operations

Accessor: `client.FlexV1InteractionTransfer` · Source: `src/TwilioSdk/Api/FlexV1InteractionTransfer.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateInteractionTransfer

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateInteractionTransfer(CreateInteractionTransferRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InteractionSid`, `ChannelSid`
- **Returns**: `FlexV1InteractionInteractionChannelInteractionTransfer`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateInteractionTransferRequest` | `src/TwilioSdk/Requests/FlexV1InteractionTransfer/CreateInteractionTransferRequest.cs` |
| `FlexV1InteractionInteractionChannelInteractionTransfer` | `src/TwilioSdk/Models/FlexV1InteractionInteractionChannelInteractionTransfer.cs` |

### FetchInteractionTransfer

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchInteractionTransfer(FetchInteractionTransferRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InteractionSid`, `ChannelSid`, `Sid`
- **Returns**: `FlexV1InteractionInteractionChannelInteractionTransfer`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchInteractionTransferRequest` | `src/TwilioSdk/Requests/FlexV1InteractionTransfer/FetchInteractionTransferRequest.cs` |
| `FlexV1InteractionInteractionChannelInteractionTransfer` | `src/TwilioSdk/Models/FlexV1InteractionInteractionChannelInteractionTransfer.cs` |

### UpdateInteractionTransfer

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateInteractionTransfer(UpdateInteractionTransferRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InteractionSid`, `ChannelSid`, `Sid`
- **Returns**: `FlexV1InteractionInteractionChannelInteractionTransfer`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateInteractionTransferRequest` | `src/TwilioSdk/Requests/FlexV1InteractionTransfer/UpdateInteractionTransferRequest.cs` |
| `FlexV1InteractionInteractionChannelInteractionTransfer` | `src/TwilioSdk/Models/FlexV1InteractionInteractionChannelInteractionTransfer.cs` |


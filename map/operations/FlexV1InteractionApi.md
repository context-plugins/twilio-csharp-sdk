<!-- Generated file — do not edit; regenerated with the SDK. -->

# FlexV1InteractionApi — operations

Accessor: `client.FlexV1InteractionApi` · Source: `src/TwilioSdk/Api/FlexV1InteractionApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateInteraction

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateInteraction(CreateInteractionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Channel`
- **Returns**: `FlexV1Interaction`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateInteractionRequest` | `src/TwilioSdk/Requests/FlexV1InteractionApi/CreateInteractionRequest.cs` |
| `FlexV1Interaction` | `src/TwilioSdk/Models/FlexV1Interaction.cs` |

### FetchInteraction2

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchInteraction2(FetchInteraction2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `FlexV1Interaction`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchInteraction2Request` | `src/TwilioSdk/Requests/FlexV1InteractionApi/FetchInteraction2Request.cs` |
| `FlexV1Interaction` | `src/TwilioSdk/Models/FlexV1Interaction.cs` |

### UpdateInteraction

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateInteraction(UpdateInteractionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `FlexV1Interaction`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateInteractionRequest` | `src/TwilioSdk/Requests/FlexV1InteractionApi/UpdateInteractionRequest.cs` |
| `FlexV1Interaction` | `src/TwilioSdk/Models/FlexV1Interaction.cs` |


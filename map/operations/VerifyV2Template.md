<!-- Generated file — do not edit; regenerated with the SDK. -->

# VerifyV2Template — operations

Accessor: `client.VerifyV2Template` · Source: `src/TwilioSdk/Api/VerifyV2Template.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListVerificationTemplate

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListVerificationTemplate(ListVerificationTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `FriendlyName` ← `FriendlyName`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListVerificationTemplateResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListVerificationTemplateRequest` | `src/TwilioSdk/Requests/VerifyV2Template/ListVerificationTemplateRequest.cs` |
| `ListVerificationTemplateResponse` | `src/TwilioSdk/Models/ListVerificationTemplateResponse.cs` |


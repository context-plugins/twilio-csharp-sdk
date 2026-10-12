<!-- Generated file — do not edit; regenerated with the SDK. -->

# Contentv1ApprovalCreate — operations

Accessor: `client.Contentv1ApprovalCreate` · Source: `src/TwilioSdk/Api/Contentv1ApprovalCreate.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateApprovalCreate

- **Server group**: `Default2`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateApprovalCreate(CreateApprovalCreateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContentSid`, `Body`
- **Returns**: `ContentV1ContentApprovalCreate`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateApprovalCreateRequest` | `src/TwilioSdk/Requests/Contentv1ApprovalCreate/CreateApprovalCreateRequest.cs` |
| `ContentApprovalRequest` | `src/TwilioSdk/Models/ContentApprovalRequest.cs` |
| `ContentV1ContentApprovalCreate` | `src/TwilioSdk/Models/ContentV1ContentApprovalCreate.cs` |


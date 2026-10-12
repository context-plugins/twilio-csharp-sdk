<!-- Generated file — do not edit; regenerated with the SDK. -->

# MessagingV1ExternalCampaignApi — operations

Accessor: `client.MessagingV1ExternalCampaignApi` · Source: `src/TwilioSdk/Api/MessagingV1ExternalCampaignApi.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateExternalCampaign

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateExternalCampaign(CreateExternalCampaignRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CampaignId`, `MessagingServiceSid`
- **Returns**: `MessagingV1ExternalCampaign`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateExternalCampaignRequest` | `src/TwilioSdk/Requests/MessagingV1ExternalCampaignApi/CreateExternalCampaignRequest.cs` |
| `MessagingV1ExternalCampaign` | `src/TwilioSdk/Models/MessagingV1ExternalCampaign.cs` |


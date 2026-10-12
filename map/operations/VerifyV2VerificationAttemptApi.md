<!-- Generated file — do not edit; regenerated with the SDK. -->

# VerifyV2VerificationAttemptApi — operations

Accessor: `client.VerifyV2VerificationAttemptApi` · Source: `src/TwilioSdk/Api/VerifyV2VerificationAttemptApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchVerificationAttempt

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchVerificationAttempt(FetchVerificationAttemptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `VerifyV2VerificationAttempt`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchVerificationAttemptRequest` | `src/TwilioSdk/Requests/VerifyV2VerificationAttemptApi/FetchVerificationAttemptRequest.cs` |
| `VerifyV2VerificationAttempt` | `src/TwilioSdk/Models/VerifyV2VerificationAttempt.cs` |

### ListVerificationAttempt

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListVerificationAttempt(ListVerificationAttemptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `DateCreatedAfter` ← `DateCreatedAfter`, `DateCreatedBefore` ← `DateCreatedBefore`, `ChannelData.To` ← `ChannelDataTo`, `Country` ← `Country`, `Channel` ← `Channel`, `VerifyServiceSid` ← `VerifyServiceSid`, `VerificationSid` ← `VerificationSid`, `Status` ← `Status`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListVerificationAttemptResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListVerificationAttemptRequest` | `src/TwilioSdk/Requests/VerifyV2VerificationAttemptApi/ListVerificationAttemptRequest.cs` |
| `VerificationAttemptEnumChannels` | `src/TwilioSdk/Models/Enums/VerificationAttemptEnumChannels.cs` |
| `VerificationAttemptEnumConversionStatus` | `src/TwilioSdk/Models/Enums/VerificationAttemptEnumConversionStatus.cs` |
| `ListVerificationAttemptResponse` | `src/TwilioSdk/Models/ListVerificationAttemptResponse.cs` |


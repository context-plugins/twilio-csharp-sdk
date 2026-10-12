<!-- Generated file — do not edit; regenerated with the SDK. -->

# VerifyV2Bucket — operations

Accessor: `client.VerifyV2Bucket` · Source: `src/TwilioSdk/Api/VerifyV2Bucket.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateBucket

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateBucket(CreateBucketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `RateLimitSid`, `Max`, `Interval`
- **Returns**: `VerifyV2ServiceRateLimitBucket`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateBucketRequest` | `src/TwilioSdk/Requests/VerifyV2Bucket/CreateBucketRequest.cs` |
| `VerifyV2ServiceRateLimitBucket` | `src/TwilioSdk/Models/VerifyV2ServiceRateLimitBucket.cs` |

### DeleteBucket

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteBucket(DeleteBucketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `RateLimitSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteBucketRequest` | `src/TwilioSdk/Requests/VerifyV2Bucket/DeleteBucketRequest.cs` |

### FetchBucket

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchBucket(FetchBucketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `RateLimitSid`, `Sid`
- **Returns**: `VerifyV2ServiceRateLimitBucket`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchBucketRequest` | `src/TwilioSdk/Requests/VerifyV2Bucket/FetchBucketRequest.cs` |
| `VerifyV2ServiceRateLimitBucket` | `src/TwilioSdk/Models/VerifyV2ServiceRateLimitBucket.cs` |

### ListBucket

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListBucket(ListBucketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `RateLimitSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListBucketResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListBucketRequest` | `src/TwilioSdk/Requests/VerifyV2Bucket/ListBucketRequest.cs` |
| `ListBucketResponse` | `src/TwilioSdk/Models/ListBucketResponse.cs` |

### UpdateBucket

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateBucket(UpdateBucketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `RateLimitSid`, `Sid`
- **Returns**: `VerifyV2ServiceRateLimitBucket`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateBucketRequest` | `src/TwilioSdk/Requests/VerifyV2Bucket/UpdateBucketRequest.cs` |
| `VerifyV2ServiceRateLimitBucket` | `src/TwilioSdk/Models/VerifyV2ServiceRateLimitBucket.cs` |


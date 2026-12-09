<!-- Generated file — do not edit; regenerated with the SDK. -->

# AmazonKinesisAnalytics — operations

Accessor: `client.AmazonKinesisAnalytics` · Source: `src/AmazonManagedApacheFlink/Api/AmazonKinesisAnalytics.cs` · 31 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddApplicationCloudWatchLoggingOption

- **Auth**: `options.Sigv4`
- **Signature**: `AddApplicationCloudWatchLoggingOption(AddApplicationCloudWatchLoggingOptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AddApplicationCloudWatchLoggingOptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddApplicationCloudWatchLoggingOptionOperationRequest` | `src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/AddApplicationCloudWatchLoggingOptionOperationRequest.cs` |
| `XAmzTarget` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTarget.cs` |
| `AddApplicationCloudWatchLoggingOptionError` | `src/AmazonManagedApacheFlink/Errors/AddApplicationCloudWatchLoggingOptionError.cs` |

### AddApplicationInput

- **Auth**: `options.Sigv4`
- **Signature**: `AddApplicationInput(AddApplicationInputOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AddApplicationInputError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddApplicationInputOperationRequest` | `src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/AddApplicationInputOperationRequest.cs` |
| `XAmzTargetAddApplicationInput` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetAddApplicationInput.cs` |
| `AddApplicationInputError` | `src/AmazonManagedApacheFlink/Errors/AddApplicationInputError.cs` |

### AddApplicationInputProcessingConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `AddApplicationInputProcessingConfiguration(AddApplicationInputProcessingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AddApplicationInputProcessingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddApplicationInputProcessingConfigurationOperationRequest` | `src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/AddApplicationInputProcessingConfigurationOperationRequest.cs` |
| `XAmzTargetAddApplicationInputProcessingConfiguration` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetAddApplicationInputProcessingConfiguration.cs` |
| `AddApplicationInputProcessingConfigurationError` | `src/AmazonManagedApacheFlink/Errors/AddApplicationInputProcessingConfigurationError.cs` |

### AddApplicationOutput

- **Auth**: `options.Sigv4`
- **Signature**: `AddApplicationOutput(AddApplicationOutputOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AddApplicationOutputError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddApplicationOutputOperationRequest` | `src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/AddApplicationOutputOperationRequest.cs` |
| `XAmzTargetAddApplicationOutput` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetAddApplicationOutput.cs` |
| `AddApplicationOutputError` | `src/AmazonManagedApacheFlink/Errors/AddApplicationOutputError.cs` |

### AddApplicationReferenceDataSource

- **Auth**: `options.Sigv4`
- **Signature**: `AddApplicationReferenceDataSource(AddApplicationReferenceDataSourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AddApplicationReferenceDataSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddApplicationReferenceDataSourceOperationRequest` | `src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/AddApplicationReferenceDataSourceOperationRequest.cs` |
| `XAmzTargetAddApplicationReferenceDataSource` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetAddApplicationReferenceDataSource.cs` |
| `AddApplicationReferenceDataSourceError` | `src/AmazonManagedApacheFlink/Errors/AddApplicationReferenceDataSourceError.cs` |

### AddApplicationVpcConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `AddApplicationVpcConfiguration(AddApplicationVpcConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AddApplicationVpcConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddApplicationVpcConfigurationOperationRequest` | `src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/AddApplicationVpcConfigurationOperationRequest.cs` |
| `XAmzTargetAddApplicationVpcConfiguration` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetAddApplicationVpcConfiguration.cs` |
| `AddApplicationVpcConfigurationError` | `src/AmazonManagedApacheFlink/Errors/AddApplicationVpcConfigurationError.cs` |

### CreateApplication

- **Auth**: `options.Sigv4`
- **Signature**: `CreateApplication(CreateApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateApplicationOperationRequest` | `src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/CreateApplicationOperationRequest.cs` |
| `XAmzTargetCreateApplication` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetCreateApplication.cs` |
| `CreateApplicationError` | `src/AmazonManagedApacheFlink/Errors/CreateApplicationError.cs` |

### CreateApplicationPresignedUrl

- **Auth**: `options.Sigv4`
- **Signature**: `CreateApplicationPresignedUrl(CreateApplicationPresignedUrlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateApplicationPresignedUrlError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateApplicationPresignedUrlOperationRequest` | `src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/CreateApplicationPresignedUrlOperationRequest.cs` |
| `XAmzTargetCreateApplicationPresignedUrl` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetCreateApplicationPresignedUrl.cs` |
| `CreateApplicationPresignedUrlError` | `src/AmazonManagedApacheFlink/Errors/CreateApplicationPresignedUrlError.cs` |

### CreateApplicationSnapshot

- **Auth**: `options.Sigv4`
- **Signature**: `CreateApplicationSnapshot(CreateApplicationSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateApplicationSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateApplicationSnapshotOperationRequest` | `src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/CreateApplicationSnapshotOperationRequest.cs` |
| `XAmzTargetCreateApplicationSnapshot` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetCreateApplicationSnapshot.cs` |
| `CreateApplicationSnapshotError` | `src/AmazonManagedApacheFlink/Errors/CreateApplicationSnapshotError.cs` |

### DeleteApplication

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteApplication(DeleteApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApplicationOperationRequest` | `src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/DeleteApplicationOperationRequest.cs` |
| `XAmzTargetDeleteApplication` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetDeleteApplication.cs` |
| `DeleteApplicationError` | `src/AmazonManagedApacheFlink/Errors/DeleteApplicationError.cs` |

### DeleteApplicationCloudWatchLoggingOption

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteApplicationCloudWatchLoggingOption(DeleteApplicationCloudWatchLoggingOptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteApplicationCloudWatchLoggingOptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApplicationCloudWatchLoggingOptionOperationRequest` | `src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/DeleteApplicationCloudWatchLoggingOptionOperationRequest.cs` |
| `XAmzTargetDeleteApplicationCloudWatchLoggingOption` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetDeleteApplicationCloudWatchLoggingOption.cs` |
| `DeleteApplicationCloudWatchLoggingOptionError` | `src/AmazonManagedApacheFlink/Errors/DeleteApplicationCloudWatchLoggingOptionError.cs` |

### DeleteApplicationInputProcessingConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteApplicationInputProcessingConfiguration(DeleteApplicationInputProcessingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteApplicationInputProcessingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApplicationInputProcessingConfigurationOperationRequest` | `src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/DeleteApplicationInputProcessingConfigurationOperationRequest.cs` |
| `XAmzTargetDeleteApplicationInputProcessingConfiguration` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetDeleteApplicationInputProcessingConfiguration.cs` |
| `DeleteApplicationInputProcessingConfigurationError` | `src/AmazonManagedApacheFlink/Errors/DeleteApplicationInputProcessingConfigurationError.cs` |

### DeleteApplicationOutput

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteApplicationOutput(DeleteApplicationOutputOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteApplicationOutputError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApplicationOutputOperationRequest` | `src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/DeleteApplicationOutputOperationRequest.cs` |
| `XAmzTargetDeleteApplicationOutput` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetDeleteApplicationOutput.cs` |
| `DeleteApplicationOutputError` | `src/AmazonManagedApacheFlink/Errors/DeleteApplicationOutputError.cs` |

### DeleteApplicationReferenceDataSource

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteApplicationReferenceDataSource(DeleteApplicationReferenceDataSourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteApplicationReferenceDataSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApplicationReferenceDataSourceOperationRequest` | `src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/DeleteApplicationReferenceDataSourceOperationRequest.cs` |
| `XAmzTargetDeleteApplicationReferenceDataSource` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetDeleteApplicationReferenceDataSource.cs` |
| `DeleteApplicationReferenceDataSourceError` | `src/AmazonManagedApacheFlink/Errors/DeleteApplicationReferenceDataSourceError.cs` |

### DeleteApplicationSnapshot

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteApplicationSnapshot(DeleteApplicationSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteApplicationSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApplicationSnapshotOperationRequest` | `src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/DeleteApplicationSnapshotOperationRequest.cs` |
| `XAmzTargetDeleteApplicationSnapshot` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetDeleteApplicationSnapshot.cs` |
| `DeleteApplicationSnapshotError` | `src/AmazonManagedApacheFlink/Errors/DeleteApplicationSnapshotError.cs` |

### DeleteApplicationVpcConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteApplicationVpcConfiguration(DeleteApplicationVpcConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteApplicationVpcConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApplicationVpcConfigurationOperationRequest` | `src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/DeleteApplicationVpcConfigurationOperationRequest.cs` |
| `XAmzTargetDeleteApplicationVpcConfiguration` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetDeleteApplicationVpcConfiguration.cs` |
| `DeleteApplicationVpcConfigurationError` | `src/AmazonManagedApacheFlink/Errors/DeleteApplicationVpcConfigurationError.cs` |

### DescribeApplication

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeApplication(DescribeApplicationRequest1 request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeApplicationRequest1` | `src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/DescribeApplicationRequest1.cs` |
| `XAmzTargetDescribeApplication` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetDescribeApplication.cs` |
| `DescribeApplicationError` | `src/AmazonManagedApacheFlink/Errors/DescribeApplicationError.cs` |

### DescribeApplicationSnapshot

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeApplicationSnapshot(DescribeApplicationSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeApplicationSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeApplicationSnapshotOperationRequest` | `src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/DescribeApplicationSnapshotOperationRequest.cs` |
| `XAmzTargetDescribeApplicationSnapshot` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetDescribeApplicationSnapshot.cs` |
| `DescribeApplicationSnapshotError` | `src/AmazonManagedApacheFlink/Errors/DescribeApplicationSnapshotError.cs` |

### DescribeApplicationVersion

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeApplicationVersion(DescribeApplicationVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeApplicationVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeApplicationVersionOperationRequest` | `src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/DescribeApplicationVersionOperationRequest.cs` |
| `XAmzTargetDescribeApplicationVersion` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetDescribeApplicationVersion.cs` |
| `DescribeApplicationVersionError` | `src/AmazonManagedApacheFlink/Errors/DescribeApplicationVersionError.cs` |

### DiscoverInputSchema

- **Auth**: `options.Sigv4`
- **Signature**: `DiscoverInputSchema(DiscoverInputSchemaOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DiscoverInputSchemaError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DiscoverInputSchemaOperationRequest` | `src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/DiscoverInputSchemaOperationRequest.cs` |
| `XAmzTargetDiscoverInputSchema` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetDiscoverInputSchema.cs` |
| `DiscoverInputSchemaError` | `src/AmazonManagedApacheFlink/Errors/DiscoverInputSchemaError.cs` |

### ListApplicationSnapshots

- **Auth**: `options.Sigv4`
- **Signature**: `ListApplicationSnapshots(ListApplicationSnapshotsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListApplicationSnapshotsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListApplicationSnapshotsOperationRequest` | `src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/ListApplicationSnapshotsOperationRequest.cs` |
| `XAmzTargetListApplicationSnapshots` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetListApplicationSnapshots.cs` |
| `ListApplicationSnapshotsError` | `src/AmazonManagedApacheFlink/Errors/ListApplicationSnapshotsError.cs` |

### ListApplicationVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListApplicationVersions(ListApplicationVersionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListApplicationVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListApplicationVersionsOperationRequest` | `src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/ListApplicationVersionsOperationRequest.cs` |
| `XAmzTargetListApplicationVersions` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetListApplicationVersions.cs` |
| `ListApplicationVersionsError` | `src/AmazonManagedApacheFlink/Errors/ListApplicationVersionsError.cs` |

### ListApplications

- **Auth**: `options.Sigv4`
- **Signature**: `ListApplications(ListApplicationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListApplicationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListApplicationsOperationRequest` | `src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/ListApplicationsOperationRequest.cs` |
| `XAmzTargetListApplications` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetListApplications.cs` |
| `ListApplicationsError` | `src/AmazonManagedApacheFlink/Errors/ListApplicationsError.cs` |

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceOperationRequest` | `src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/ListTagsForResourceOperationRequest.cs` |
| `XAmzTargetListTagsForResource` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetListTagsForResource.cs` |
| `ListTagsForResourceError` | `src/AmazonManagedApacheFlink/Errors/ListTagsForResourceError.cs` |

### RollbackApplication

- **Auth**: `options.Sigv4`
- **Signature**: `RollbackApplication(RollbackApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RollbackApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RollbackApplicationOperationRequest` | `src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/RollbackApplicationOperationRequest.cs` |
| `XAmzTargetRollbackApplication` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetRollbackApplication.cs` |
| `RollbackApplicationError` | `src/AmazonManagedApacheFlink/Errors/RollbackApplicationError.cs` |

### StartApplication

- **Auth**: `options.Sigv4`
- **Signature**: `StartApplication(StartApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StartApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartApplicationOperationRequest` | `src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/StartApplicationOperationRequest.cs` |
| `XAmzTargetStartApplication` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetStartApplication.cs` |
| `StartApplicationError` | `src/AmazonManagedApacheFlink/Errors/StartApplicationError.cs` |

### StopApplication

- **Auth**: `options.Sigv4`
- **Signature**: `StopApplication(StopApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StopApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopApplicationOperationRequest` | `src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/StopApplicationOperationRequest.cs` |
| `XAmzTargetStopApplication` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetStopApplication.cs` |
| `StopApplicationError` | `src/AmazonManagedApacheFlink/Errors/StopApplicationError.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceOperationRequest` | `src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/TagResourceOperationRequest.cs` |
| `XAmzTargetTagResource` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResourceError` | `src/AmazonManagedApacheFlink/Errors/TagResourceError.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceOperationRequest` | `src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/UntagResourceOperationRequest.cs` |
| `XAmzTargetUntagResource` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResourceError` | `src/AmazonManagedApacheFlink/Errors/UntagResourceError.cs` |

### UpdateApplication

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateApplication(UpdateApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateApplicationOperationRequest` | `src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/UpdateApplicationOperationRequest.cs` |
| `XAmzTargetUpdateApplication` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetUpdateApplication.cs` |
| `UpdateApplicationError` | `src/AmazonManagedApacheFlink/Errors/UpdateApplicationError.cs` |

### UpdateApplicationMaintenanceConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateApplicationMaintenanceConfiguration(UpdateApplicationMaintenanceConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateApplicationMaintenanceConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateApplicationMaintenanceConfigurationOperationRequest` | `src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/UpdateApplicationMaintenanceConfigurationOperationRequest.cs` |
| `XAmzTargetUpdateApplicationMaintenanceConfiguration` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetUpdateApplicationMaintenanceConfiguration.cs` |
| `UpdateApplicationMaintenanceConfigurationError` | `src/AmazonManagedApacheFlink/Errors/UpdateApplicationMaintenanceConfigurationError.cs` |


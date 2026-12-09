<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonManagedApacheFlink/Api/Operations.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeApplicationOperation

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeApplicationOperation(DescribeApplicationOperationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeApplicationOperationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeApplicationOperationOperationRequest` | `src/AmazonManagedApacheFlink/Requests/Operations/DescribeApplicationOperationOperationRequest.cs` |
| `XAmzTargetDescribeApplicationOperation` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetDescribeApplicationOperation.cs` |
| `DescribeApplicationOperationError` | `src/AmazonManagedApacheFlink/Errors/DescribeApplicationOperationError.cs` |

### DescribeSnapshotOperation

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeSnapshotOperation(DescribeSnapshotOperationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeSnapshotOperationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeSnapshotOperationOperationRequest` | `src/AmazonManagedApacheFlink/Requests/Operations/DescribeSnapshotOperationOperationRequest.cs` |
| `XAmzTargetDescribeSnapshotOperation` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetDescribeSnapshotOperation.cs` |
| `DescribeSnapshotOperationError` | `src/AmazonManagedApacheFlink/Errors/DescribeSnapshotOperationError.cs` |

### DiscoverInputSchema2

- **Auth**: `options.Sigv4`
- **Signature**: `DiscoverInputSchema2(DiscoverInputSchema2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DiscoverInputSchema2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DiscoverInputSchema2Request` | `src/AmazonManagedApacheFlink/Requests/Operations/DiscoverInputSchema2Request.cs` |
| `XAmzTargetDiscoverInputSchema` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetDiscoverInputSchema.cs` |
| `DiscoverInputSchema2Error` | `src/AmazonManagedApacheFlink/Errors/DiscoverInputSchema2Error.cs` |

### ListApplicationOperations

- **Auth**: `options.Sigv4`
- **Signature**: `ListApplicationOperations(ListApplicationOperationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListApplicationOperationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListApplicationOperationsOperationRequest` | `src/AmazonManagedApacheFlink/Requests/Operations/ListApplicationOperationsOperationRequest.cs` |
| `XAmzTargetListApplicationOperations` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetListApplicationOperations.cs` |
| `ListApplicationOperationsError` | `src/AmazonManagedApacheFlink/Errors/ListApplicationOperationsError.cs` |

### ListSnapshotOperations

- **Auth**: `options.Sigv4`
- **Signature**: `ListSnapshotOperations(ListSnapshotOperationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListSnapshotOperationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSnapshotOperationsOperationRequest` | `src/AmazonManagedApacheFlink/Requests/Operations/ListSnapshotOperationsOperationRequest.cs` |
| `XAmzTargetListSnapshotOperations` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetListSnapshotOperations.cs` |
| `ListSnapshotOperationsError` | `src/AmazonManagedApacheFlink/Errors/ListSnapshotOperationsError.cs` |

### RollbackApplication2

- **Auth**: `options.Sigv4`
- **Signature**: `RollbackApplication2(RollbackApplication2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RollbackApplication2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RollbackApplication2Request` | `src/AmazonManagedApacheFlink/Requests/Operations/RollbackApplication2Request.cs` |
| `XAmzTargetRollbackApplication` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetRollbackApplication.cs` |
| `RollbackApplication2Error` | `src/AmazonManagedApacheFlink/Errors/RollbackApplication2Error.cs` |


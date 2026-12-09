<!-- Generated file — do not edit; regenerated with the SDK. -->

# Snapshot — operations

Accessor: `client.Snapshot` · Source: `src/AmazonManagedApacheFlink/Api/Snapshot.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSnapshot

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSnapshot(CreateSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSnapshotOperationRequest` | `src/AmazonManagedApacheFlink/Requests/Snapshot/CreateSnapshotOperationRequest.cs` |
| `XAmzTargetAmazonKinesisAnalyticsSnapshotApi` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetAmazonKinesisAnalyticsSnapshotApi.cs` |
| `CreateSnapshotError` | `src/AmazonManagedApacheFlink/Errors/CreateSnapshotError.cs` |

### DeleteSnapshot

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSnapshot(DeleteSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSnapshotOperationRequest` | `src/AmazonManagedApacheFlink/Requests/Snapshot/DeleteSnapshotOperationRequest.cs` |
| `XAmzTargetDeleteSnapshot` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetDeleteSnapshot.cs` |
| `DeleteSnapshotError` | `src/AmazonManagedApacheFlink/Errors/DeleteSnapshotError.cs` |

### DescribeSnapshot

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeSnapshot(DescribeSnapshotRequest1 request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeSnapshotRequest1` | `src/AmazonManagedApacheFlink/Requests/Snapshot/DescribeSnapshotRequest1.cs` |
| `XAmzTargetDescribeSnapshot` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetDescribeSnapshot.cs` |
| `DescribeSnapshotError` | `src/AmazonManagedApacheFlink/Errors/DescribeSnapshotError.cs` |

### ExportSnapshot

- **Auth**: `options.Sigv4`
- **Signature**: `ExportSnapshot(ExportSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ExportSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExportSnapshotOperationRequest` | `src/AmazonManagedApacheFlink/Requests/Snapshot/ExportSnapshotOperationRequest.cs` |
| `XAmzTargetExportSnapshot` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetExportSnapshot.cs` |
| `ExportSnapshotError` | `src/AmazonManagedApacheFlink/Errors/ExportSnapshotError.cs` |

### ImportSnapshot

- **Auth**: `options.Sigv4`
- **Signature**: `ImportSnapshot(ImportSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ImportSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ImportSnapshotOperationRequest` | `src/AmazonManagedApacheFlink/Requests/Snapshot/ImportSnapshotOperationRequest.cs` |
| `XAmzTargetImportSnapshot` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetImportSnapshot.cs` |
| `ImportSnapshotError` | `src/AmazonManagedApacheFlink/Errors/ImportSnapshotError.cs` |

### ListSnapshots

- **Auth**: `options.Sigv4`
- **Signature**: `ListSnapshots(ListSnapshotsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListSnapshotsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSnapshotsOperationRequest` | `src/AmazonManagedApacheFlink/Requests/Snapshot/ListSnapshotsOperationRequest.cs` |
| `XAmzTargetListSnapshots` | `src/AmazonManagedApacheFlink/Models/Enums/XAmzTargetListSnapshots.cs` |
| `ListSnapshotsError` | `src/AmazonManagedApacheFlink/Errors/ListSnapshotsError.cs` |


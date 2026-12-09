# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonManagedApacheFlinkClient](src/AmazonManagedApacheFlink/AmazonManagedApacheFlinkClient.cs)

## AmazonKinesisAnalytics

> Source: [AmazonKinesisAnalytics](src/AmazonManagedApacheFlink/Api/AmazonKinesisAnalytics.cs)

<details>
<summary><code>Task AddApplicationCloudWatchLoggingOption(AddApplicationCloudWatchLoggingOptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds an Amazon CloudWatch log stream to monitor application configuration errors.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonKinesisAnalytics.AddApplicationCloudWatchLoggingOption(
        new AddApplicationCloudWatchLoggingOptionOperationRequest
        {
            XAmzTarget = XAmzTarget.KinesisAnalytics20180523AddApplicationCloudWatchLoggingOption,
        });
}
catch (ApiException<AddApplicationCloudWatchLoggingOptionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddApplicationCloudWatchLoggingOptionOperationRequest](src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/AddApplicationCloudWatchLoggingOptionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[AddApplicationCloudWatchLoggingOptionError](src/AmazonManagedApacheFlink/Errors/AddApplicationCloudWatchLoggingOptionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AddApplicationInput(AddApplicationInputOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a streaming source to your SQL-based Kinesis Data Analytics application. You can add a streaming source when you create an application, or you can use this operation to add a streaming source after you create an application. For more information, see CreateApplication. Any configuration update, including adding a streaming source using this operation, results in a new version of the application. You can use the DescribeApplication operation to find the current application version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonKinesisAnalytics.AddApplicationInput(new AddApplicationInputOperationRequest
    {
        XAmzTarget = XAmzTargetAddApplicationInput.KinesisAnalytics20180523AddApplicationInput,
    });
}
catch (ApiException<AddApplicationInputError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddApplicationInputOperationRequest](src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/AddApplicationInputOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[AddApplicationInputError](src/AmazonManagedApacheFlink/Errors/AddApplicationInputError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AddApplicationInputProcessingConfiguration(AddApplicationInputProcessingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds an InputProcessingConfiguration to a SQL-based Kinesis Data Analytics application. An input processor pre-processes records on the input stream before the application's SQL code executes. Currently, the only input processor available is Amazon Lambda.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonKinesisAnalytics.AddApplicationInputProcessingConfiguration(
        new AddApplicationInputProcessingConfigurationOperationRequest
        {
            XAmzTarget = XAmzTargetAddApplicationInputProcessingConfiguration.KinesisAnalytics20180523AddApplicationInputProcessingConfiguration,
        });
}
catch (ApiException<AddApplicationInputProcessingConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddApplicationInputProcessingConfigurationOperationRequest](src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/AddApplicationInputProcessingConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[AddApplicationInputProcessingConfigurationError](src/AmazonManagedApacheFlink/Errors/AddApplicationInputProcessingConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AddApplicationOutput(AddApplicationOutputOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds an external destination to your SQL-based Kinesis Data Analytics application. If you want Kinesis Data Analytics to deliver data from an in-application stream within your application to an external destination (such as an Kinesis data stream, a Kinesis Data Firehose delivery stream, or an Amazon Lambda function), you add the relevant configuration to your application using this operation. You can configure one or more outputs for your application. Each output configuration maps an in-application stream and an external destination. You can use one of the output configurations to deliver data from your in-application error stream to an external destination so that you can analyze the errors. Any configuration update, including adding a streaming source using this operation, results in a new version of the application. You can use the DescribeApplication operation to find the current application version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonKinesisAnalytics.AddApplicationOutput(new AddApplicationOutputOperationRequest
    {
        XAmzTarget = XAmzTargetAddApplicationOutput.KinesisAnalytics20180523AddApplicationOutput,
    });
}
catch (ApiException<AddApplicationOutputError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddApplicationOutputOperationRequest](src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/AddApplicationOutputOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[AddApplicationOutputError](src/AmazonManagedApacheFlink/Errors/AddApplicationOutputError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AddApplicationReferenceDataSource(AddApplicationReferenceDataSourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a reference data source to an existing SQL-based Kinesis Data Analytics application. Kinesis Data Analytics reads reference data (that is, an Amazon S3 object) and creates an in-application table within your application. In the request, you provide the source (S3 bucket name and object key name), name of the in-application table to create, and the necessary mapping information that describes how data in an Amazon S3 object maps to columns in the resulting in-application table.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonKinesisAnalytics.AddApplicationReferenceDataSource(
        new AddApplicationReferenceDataSourceOperationRequest
        {
            XAmzTarget = XAmzTargetAddApplicationReferenceDataSource.KinesisAnalytics20180523AddApplicationReferenceDataSource,
        });
}
catch (ApiException<AddApplicationReferenceDataSourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddApplicationReferenceDataSourceOperationRequest](src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/AddApplicationReferenceDataSourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[AddApplicationReferenceDataSourceError](src/AmazonManagedApacheFlink/Errors/AddApplicationReferenceDataSourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AddApplicationVpcConfiguration(AddApplicationVpcConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a Virtual Private Cloud (VPC) configuration to the application. Applications can use VPCs to store and access resources securely. Note the following about VPC configurations for Managed Service for Apache Flink applications: VPC configurations are not supported for SQL applications. When a VPC is added to a Managed Service for Apache Flink application, the application can no longer be accessed from the Internet directly. To enable Internet access to the application, add an Internet gateway to your VPC.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonKinesisAnalytics.AddApplicationVpcConfiguration(
        new AddApplicationVpcConfigurationOperationRequest
        {
            XAmzTarget = XAmzTargetAddApplicationVpcConfiguration.KinesisAnalytics20180523AddApplicationVpcConfiguration,
        });
}
catch (ApiException<AddApplicationVpcConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddApplicationVpcConfigurationOperationRequest](src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/AddApplicationVpcConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[AddApplicationVpcConfigurationError](src/AmazonManagedApacheFlink/Errors/AddApplicationVpcConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateApplication(CreateApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a Managed Service for Apache Flink application. For information about creating a Managed Service for Apache Flink application, see Creating an Application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonKinesisAnalytics.CreateApplication(new CreateApplicationOperationRequest
    {
        XAmzTarget = XAmzTargetCreateApplication.KinesisAnalytics20180523CreateApplication,
    });
}
catch (ApiException<CreateApplicationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateApplicationOperationRequest](src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/CreateApplicationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[CreateApplicationError](src/AmazonManagedApacheFlink/Errors/CreateApplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateApplicationPresignedUrl(CreateApplicationPresignedUrlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates and returns a URL that you can use to connect to an application's extension. The IAM role or user used to call this API defines the permissions to access the extension. After the presigned URL is created, no additional permission is required to access this URL. IAM authorization policies for this API are also enforced for every HTTP request that attempts to connect to the extension. You control the amount of time that the URL will be valid using the SessionExpirationDurationInSeconds parameter. If you do not provide this parameter, the returned URL is valid for twelve hours. The URL that you get from a call to CreateApplicationPresignedUrl must be used within 3 minutes to be valid. If you first try to use the URL after the 3-minute limit expires, the service returns an HTTP 403 Forbidden error.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonKinesisAnalytics.CreateApplicationPresignedUrl(new CreateApplicationPresignedUrlOperationRequest
    {
        XAmzTarget = XAmzTargetCreateApplicationPresignedUrl.KinesisAnalytics20180523CreateApplicationPresignedUrl,
    });
}
catch (ApiException<CreateApplicationPresignedUrlError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateApplicationPresignedUrlOperationRequest](src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/CreateApplicationPresignedUrlOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[CreateApplicationPresignedUrlError](src/AmazonManagedApacheFlink/Errors/CreateApplicationPresignedUrlError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateApplicationSnapshot(CreateApplicationSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a snapshot of the application's state data.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonKinesisAnalytics.CreateApplicationSnapshot(new CreateApplicationSnapshotOperationRequest
    {
        XAmzTarget = XAmzTargetCreateApplicationSnapshot.KinesisAnalytics20180523CreateApplicationSnapshot,
    });
}
catch (ApiException<CreateApplicationSnapshotError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateApplicationSnapshotOperationRequest](src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/CreateApplicationSnapshotOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[CreateApplicationSnapshotError](src/AmazonManagedApacheFlink/Errors/CreateApplicationSnapshotError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteApplication(DeleteApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified application. Managed Service for Apache Flink halts application execution and deletes the application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonKinesisAnalytics.DeleteApplication(new DeleteApplicationOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteApplication.KinesisAnalytics20180523DeleteApplication,
    });
}
catch (ApiException<DeleteApplicationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteApplicationOperationRequest](src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/DeleteApplicationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[DeleteApplicationError](src/AmazonManagedApacheFlink/Errors/DeleteApplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteApplicationCloudWatchLoggingOption(DeleteApplicationCloudWatchLoggingOptionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an Amazon CloudWatch log stream from an SQL-based Kinesis Data Analytics application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonKinesisAnalytics.DeleteApplicationCloudWatchLoggingOption(
        new DeleteApplicationCloudWatchLoggingOptionOperationRequest
        {
            XAmzTarget = XAmzTargetDeleteApplicationCloudWatchLoggingOption.KinesisAnalytics20180523DeleteApplicationCloudWatchLoggingOption,
        });
}
catch (ApiException<DeleteApplicationCloudWatchLoggingOptionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteApplicationCloudWatchLoggingOptionOperationRequest](src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/DeleteApplicationCloudWatchLoggingOptionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[DeleteApplicationCloudWatchLoggingOptionError](src/AmazonManagedApacheFlink/Errors/DeleteApplicationCloudWatchLoggingOptionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteApplicationInputProcessingConfiguration(DeleteApplicationInputProcessingConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an InputProcessingConfiguration from an input.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonKinesisAnalytics.DeleteApplicationInputProcessingConfiguration(
        new DeleteApplicationInputProcessingConfigurationOperationRequest
        {
            XAmzTarget = XAmzTargetDeleteApplicationInputProcessingConfiguration.KinesisAnalytics20180523DeleteApplicationInputProcessingConfiguration,
        });
}
catch (ApiException<DeleteApplicationInputProcessingConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteApplicationInputProcessingConfigurationOperationRequest](src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/DeleteApplicationInputProcessingConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[DeleteApplicationInputProcessingConfigurationError](src/AmazonManagedApacheFlink/Errors/DeleteApplicationInputProcessingConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteApplicationOutput(DeleteApplicationOutputOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the output destination configuration from your SQL-based Kinesis Data Analytics application's configuration. Kinesis Data Analytics will no longer write data from the corresponding in-application stream to the external output destination.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonKinesisAnalytics.DeleteApplicationOutput(new DeleteApplicationOutputOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteApplicationOutput.KinesisAnalytics20180523DeleteApplicationOutput,
    });
}
catch (ApiException<DeleteApplicationOutputError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteApplicationOutputOperationRequest](src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/DeleteApplicationOutputOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[DeleteApplicationOutputError](src/AmazonManagedApacheFlink/Errors/DeleteApplicationOutputError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteApplicationReferenceDataSource(DeleteApplicationReferenceDataSourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a reference data source configuration from the specified SQL-based Kinesis Data Analytics application's configuration. If the application is running, Kinesis Data Analytics immediately removes the in-application table that you created using the AddApplicationReferenceDataSource operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonKinesisAnalytics.DeleteApplicationReferenceDataSource(
        new DeleteApplicationReferenceDataSourceOperationRequest
        {
            XAmzTarget = XAmzTargetDeleteApplicationReferenceDataSource.KinesisAnalytics20180523DeleteApplicationReferenceDataSource,
        });
}
catch (ApiException<DeleteApplicationReferenceDataSourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteApplicationReferenceDataSourceOperationRequest](src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/DeleteApplicationReferenceDataSourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[DeleteApplicationReferenceDataSourceError](src/AmazonManagedApacheFlink/Errors/DeleteApplicationReferenceDataSourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteApplicationSnapshot(DeleteApplicationSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a snapshot of application state.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonKinesisAnalytics.DeleteApplicationSnapshot(new DeleteApplicationSnapshotOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteApplicationSnapshot.KinesisAnalytics20180523DeleteApplicationSnapshot,
    });
}
catch (ApiException<DeleteApplicationSnapshotError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteApplicationSnapshotOperationRequest](src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/DeleteApplicationSnapshotOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[DeleteApplicationSnapshotError](src/AmazonManagedApacheFlink/Errors/DeleteApplicationSnapshotError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteApplicationVpcConfiguration(DeleteApplicationVpcConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a VPC configuration from a Managed Service for Apache Flink application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonKinesisAnalytics.DeleteApplicationVpcConfiguration(
        new DeleteApplicationVpcConfigurationOperationRequest
        {
            XAmzTarget = XAmzTargetDeleteApplicationVpcConfiguration.KinesisAnalytics20180523DeleteApplicationVpcConfiguration,
        });
}
catch (ApiException<DeleteApplicationVpcConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteApplicationVpcConfigurationOperationRequest](src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/DeleteApplicationVpcConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[DeleteApplicationVpcConfigurationError](src/AmazonManagedApacheFlink/Errors/DeleteApplicationVpcConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeApplication(DescribeApplicationRequest1 request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a specific Managed Service for Apache Flink application. If you want to retrieve a list of all applications in your account, use the ListApplications operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonKinesisAnalytics.DescribeApplication(new DescribeApplicationRequest1
    {
        XAmzTarget = XAmzTargetDescribeApplication.KinesisAnalytics20180523DescribeApplication,
    });
}
catch (ApiException<DescribeApplicationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeApplicationRequest1](src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/DescribeApplicationRequest1.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[DescribeApplicationError](src/AmazonManagedApacheFlink/Errors/DescribeApplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeApplicationSnapshot(DescribeApplicationSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a snapshot of application state data.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonKinesisAnalytics.DescribeApplicationSnapshot(new DescribeApplicationSnapshotOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeApplicationSnapshot.KinesisAnalytics20180523DescribeApplicationSnapshot,
    });
}
catch (ApiException<DescribeApplicationSnapshotError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeApplicationSnapshotOperationRequest](src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/DescribeApplicationSnapshotOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[DescribeApplicationSnapshotError](src/AmazonManagedApacheFlink/Errors/DescribeApplicationSnapshotError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeApplicationVersion(DescribeApplicationVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides a detailed description of a specified version of the application. To see a list of all the versions of an application, invoke the ListApplicationVersions operation. This operation is supported only for Managed Service for Apache Flink.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonKinesisAnalytics.DescribeApplicationVersion(new DescribeApplicationVersionOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeApplicationVersion.KinesisAnalytics20180523DescribeApplicationVersion,
    });
}
catch (ApiException<DescribeApplicationVersionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeApplicationVersionOperationRequest](src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/DescribeApplicationVersionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[DescribeApplicationVersionError](src/AmazonManagedApacheFlink/Errors/DescribeApplicationVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DiscoverInputSchema(DiscoverInputSchemaOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Infers a schema for a SQL-based Kinesis Data Analytics application by evaluating sample records on the specified streaming source (Kinesis data stream or Kinesis Data Firehose delivery stream) or Amazon S3 object. In the response, the operation returns the inferred schema and also the sample records that the operation used to infer the schema. You can use the inferred schema when configuring a streaming source for your application. When you create an application using the Kinesis Data Analytics console, the console uses this operation to infer a schema and show it in the console user interface.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonKinesisAnalytics.DiscoverInputSchema(new DiscoverInputSchemaOperationRequest
    {
        XAmzTarget = XAmzTargetDiscoverInputSchema.KinesisAnalytics20180523DiscoverInputSchema,
    });
}
catch (ApiException<DiscoverInputSchemaError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DiscoverInputSchemaOperationRequest](src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/DiscoverInputSchemaOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[DiscoverInputSchemaError](src/AmazonManagedApacheFlink/Errors/DiscoverInputSchemaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListApplicationSnapshots(ListApplicationSnapshotsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists information about the current application snapshots.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonKinesisAnalytics.ListApplicationSnapshots(new ListApplicationSnapshotsOperationRequest
    {
        XAmzTarget = XAmzTargetListApplicationSnapshots.KinesisAnalytics20180523ListApplicationSnapshots,
    });
}
catch (ApiException<ListApplicationSnapshotsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListApplicationSnapshotsOperationRequest](src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/ListApplicationSnapshotsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[ListApplicationSnapshotsError](src/AmazonManagedApacheFlink/Errors/ListApplicationSnapshotsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListApplicationVersions(ListApplicationVersionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all the versions for the specified application, including versions that were rolled back. The response also includes a summary of the configuration associated with each version. To get the complete description of a specific application version, invoke the DescribeApplicationVersion operation. This operation is supported only for Managed Service for Apache Flink.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonKinesisAnalytics.ListApplicationVersions(new ListApplicationVersionsOperationRequest
    {
        XAmzTarget = XAmzTargetListApplicationVersions.KinesisAnalytics20180523ListApplicationVersions,
    });
}
catch (ApiException<ListApplicationVersionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListApplicationVersionsOperationRequest](src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/ListApplicationVersionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[ListApplicationVersionsError](src/AmazonManagedApacheFlink/Errors/ListApplicationVersionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListApplications(ListApplicationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of Managed Service for Apache Flink applications in your account. For each application, the response includes the application name, Amazon Resource Name (ARN), and status. If you want detailed information about a specific application, use DescribeApplication.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonKinesisAnalytics.ListApplications(new ListApplicationsOperationRequest
    {
        XAmzTarget = XAmzTargetListApplications.KinesisAnalytics20180523ListApplications,
    });
}
catch (ApiException<ListApplicationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListApplicationsOperationRequest](src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/ListApplicationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[ListApplicationsError](src/AmazonManagedApacheFlink/Errors/ListApplicationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the list of key-value tags assigned to the application. For more information, see Using Tagging.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonKinesisAnalytics.ListTagsForResource(new ListTagsForResourceOperationRequest
    {
        XAmzTarget = XAmzTargetListTagsForResource.KinesisAnalytics20180523ListTagsForResource,
    });
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceOperationRequest](src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/ListTagsForResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonManagedApacheFlink/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RollbackApplication(RollbackApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Reverts the application to the previous running version. You can roll back an application if you suspect it is stuck in a transient status or in the running status. You can roll back an application only if it is in the UPDATING, AUTOSCALING, or RUNNING statuses. When you rollback an application, it loads state data from the last successful snapshot. If the application has no snapshots, Managed Service for Apache Flink rejects the rollback request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonKinesisAnalytics.RollbackApplication(new RollbackApplicationOperationRequest
    {
        XAmzTarget = XAmzTargetRollbackApplication.KinesisAnalytics20180523RollbackApplication,
    });
}
catch (ApiException<RollbackApplicationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RollbackApplicationOperationRequest](src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/RollbackApplicationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[RollbackApplicationError](src/AmazonManagedApacheFlink/Errors/RollbackApplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartApplication(StartApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts the specified Managed Service for Apache Flink application. After creating an application, you must exclusively call this operation to start your application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonKinesisAnalytics.StartApplication(new StartApplicationOperationRequest
    {
        XAmzTarget = XAmzTargetStartApplication.KinesisAnalytics20180523StartApplication,
    });
}
catch (ApiException<StartApplicationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartApplicationOperationRequest](src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/StartApplicationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[StartApplicationError](src/AmazonManagedApacheFlink/Errors/StartApplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopApplication(StopApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops the application from processing data. You can stop an application only if it is in the running status, unless you set the Force parameter to true. You can use the DescribeApplication operation to find the application status. Managed Service for Apache Flink takes a snapshot when the application is stopped, unless Force is set to true.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonKinesisAnalytics.StopApplication(new StopApplicationOperationRequest
    {
        XAmzTarget = XAmzTargetStopApplication.KinesisAnalytics20180523StopApplication,
    });
}
catch (ApiException<StopApplicationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopApplicationOperationRequest](src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/StopApplicationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[StopApplicationError](src/AmazonManagedApacheFlink/Errors/StopApplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds one or more key-value tags to a Managed Service for Apache Flink application. Note that the maximum number of application tags includes system tags. The maximum number of user-defined application tags is 50. For more information, see Using Tagging.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonKinesisAnalytics.TagResource(new TagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetTagResource.KinesisAnalytics20180523TagResource,
    });
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceOperationRequest](src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/TagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonManagedApacheFlink/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes one or more tags from a Managed Service for Apache Flink application. For more information, see Using Tagging.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonKinesisAnalytics.UntagResource(new UntagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetUntagResource.KinesisAnalytics20180523UntagResource,
    });
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceOperationRequest](src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/UntagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonManagedApacheFlink/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateApplication(UpdateApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing Managed Service for Apache Flink application. Using this operation, you can update application code, input configuration, and output configuration. Managed Service for Apache Flink updates the ApplicationVersionId each time you update your application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonKinesisAnalytics.UpdateApplication(new UpdateApplicationOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateApplication.KinesisAnalytics20180523UpdateApplication,
    });
}
catch (ApiException<UpdateApplicationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateApplicationOperationRequest](src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/UpdateApplicationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[UpdateApplicationError](src/AmazonManagedApacheFlink/Errors/UpdateApplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateApplicationMaintenanceConfiguration(UpdateApplicationMaintenanceConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the maintenance configuration of the Managed Service for Apache Flink application. You can invoke this operation on an application that is in one of the two following states: READY or RUNNING. If you invoke it when the application is in a state other than these two states, it throws a ResourceInUseException. The service makes use of the updated configuration the next time it schedules maintenance for the application. If you invoke this operation after the service schedules maintenance, the service will apply the configuration update the next time it schedules maintenance for the application. This means that you might not see the maintenance configuration update applied to the maintenance process that follows a successful invocation of this operation, but to the following maintenance process instead. To see the current maintenance configuration of your application, invoke the DescribeApplication operation. For information about application maintenance, see Managed Service for Apache Flink for Apache Flink Maintenance. This operation is supported only for Managed Service for Apache Flink.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonKinesisAnalytics.UpdateApplicationMaintenanceConfiguration(
        new UpdateApplicationMaintenanceConfigurationOperationRequest
        {
            XAmzTarget = XAmzTargetUpdateApplicationMaintenanceConfiguration.KinesisAnalytics20180523UpdateApplicationMaintenanceConfiguration,
        });
}
catch (ApiException<UpdateApplicationMaintenanceConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateApplicationMaintenanceConfigurationOperationRequest](src/AmazonManagedApacheFlink/Requests/AmazonKinesisAnalytics/UpdateApplicationMaintenanceConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[UpdateApplicationMaintenanceConfigurationError](src/AmazonManagedApacheFlink/Errors/UpdateApplicationMaintenanceConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonManagedApacheFlink/Api/Operations.cs)

<details>
<summary><code>Task DescribeApplicationOperation(DescribeApplicationOperationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides a detailed description of a specified application operation. To see a list of all the operations of an application, invoke the ListApplicationOperations operation. This operation is supported only for Managed Service for Apache Flink.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeApplicationOperation(new DescribeApplicationOperationOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeApplicationOperation.KinesisAnalytics20180523DescribeApplicationOperation,
    });
}
catch (ApiException<DescribeApplicationOperationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeApplicationOperationOperationRequest](src/AmazonManagedApacheFlink/Requests/Operations/DescribeApplicationOperationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[DescribeApplicationOperationError](src/AmazonManagedApacheFlink/Errors/DescribeApplicationOperationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeSnapshotOperation(DescribeSnapshotOperationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides a detailed description of a specified operation that was performed on an enhanced snapshot. To see a list of the operations of a snapshot, use ListSnapshotOperations. Snapshot operations are available for 90 days after they are created.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeSnapshotOperation(new DescribeSnapshotOperationOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeSnapshotOperation.KinesisAnalytics20180523DescribeSnapshotOperation,
    });
}
catch (ApiException<DescribeSnapshotOperationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeSnapshotOperationOperationRequest](src/AmazonManagedApacheFlink/Requests/Operations/DescribeSnapshotOperationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[DescribeSnapshotOperationError](src/AmazonManagedApacheFlink/Errors/DescribeSnapshotOperationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DiscoverInputSchema2(DiscoverInputSchema2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Infers a schema for a SQL-based Kinesis Data Analytics application by evaluating sample records on the specified streaming source (Kinesis data stream or Kinesis Data Firehose delivery stream) or Amazon S3 object. In the response, the operation returns the inferred schema and also the sample records that the operation used to infer the schema. You can use the inferred schema when configuring a streaming source for your application. When you create an application using the Kinesis Data Analytics console, the console uses this operation to infer a schema and show it in the console user interface.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DiscoverInputSchema2(new DiscoverInputSchema2Request
    {
        XAmzTarget = XAmzTargetDiscoverInputSchema.KinesisAnalytics20180523DiscoverInputSchema,
    });
}
catch (ApiException<DiscoverInputSchema2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DiscoverInputSchema2Request](src/AmazonManagedApacheFlink/Requests/Operations/DiscoverInputSchema2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[DiscoverInputSchema2Error](src/AmazonManagedApacheFlink/Errors/DiscoverInputSchema2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListApplicationOperations(ListApplicationOperationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all the operations performed for the specified application such as UpdateApplication, StartApplication etc. The response also includes a summary of the operation. To get the complete description of a specific operation, invoke the DescribeApplicationOperation operation. This operation is supported only for Managed Service for Apache Flink.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListApplicationOperations(new ListApplicationOperationsOperationRequest
    {
        XAmzTarget = XAmzTargetListApplicationOperations.KinesisAnalytics20180523ListApplicationOperations,
    });
}
catch (ApiException<ListApplicationOperationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListApplicationOperationsOperationRequest](src/AmazonManagedApacheFlink/Requests/Operations/ListApplicationOperationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[ListApplicationOperationsError](src/AmazonManagedApacheFlink/Errors/ListApplicationOperationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListSnapshotOperations(ListSnapshotOperationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the operations that were performed on the specified enhanced snapshot, such as CreateSnapshot, ImportSnapshot, and ExportSnapshot. The response includes a summary of each operation. You can specify only one of the SnapshotOperation or SnapshotOperationStatus filters in a request. If you specify both, InvalidArgumentException is returned. To get the complete description of a specific operation, use DescribeSnapshotOperation. Snapshot operations are available for 90 days after they are created.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListSnapshotOperations(new ListSnapshotOperationsOperationRequest
    {
        XAmzTarget = XAmzTargetListSnapshotOperations.KinesisAnalytics20180523ListSnapshotOperations,
    });
}
catch (ApiException<ListSnapshotOperationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSnapshotOperationsOperationRequest](src/AmazonManagedApacheFlink/Requests/Operations/ListSnapshotOperationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[ListSnapshotOperationsError](src/AmazonManagedApacheFlink/Errors/ListSnapshotOperationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RollbackApplication2(RollbackApplication2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Reverts the application to the previous running version. You can roll back an application if you suspect it is stuck in a transient status or in the running status. You can roll back an application only if it is in the UPDATING, AUTOSCALING, or RUNNING statuses. When you rollback an application, it loads state data from the last successful snapshot. If the application has no snapshots, Managed Service for Apache Flink rejects the rollback request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RollbackApplication2(new RollbackApplication2Request
    {
        XAmzTarget = XAmzTargetRollbackApplication.KinesisAnalytics20180523RollbackApplication,
    });
}
catch (ApiException<RollbackApplication2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RollbackApplication2Request](src/AmazonManagedApacheFlink/Requests/Operations/RollbackApplication2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[RollbackApplication2Error](src/AmazonManagedApacheFlink/Errors/RollbackApplication2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Snapshot

> Source: [Snapshot](src/AmazonManagedApacheFlink/Api/Snapshot.cs)

<details>
<summary><code>Task CreateSnapshot(CreateSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an enhanced snapshot of the state data of a running Managed Service for Apache Flink application. The application must be in the RUNNING status, use Apache Flink version 1.20 or later, and use the ENHANCED_SNAPSHOTS snapshot mode. This operation is asynchronous. The response returns the snapshot ARN with the CREATING status. To check the status of the snapshot, use DescribeSnapshot. To track the progress of the operation, use DescribeSnapshotOperation. An application can have only one CreateSnapshot operation in progress at a time. For information about limits, see Managed Service for Apache Flink Quotas. For more information about snapshots, see Enhanced Snapshots.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Snapshot.CreateSnapshot(new CreateSnapshotOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonKinesisAnalyticsSnapshotApi.KinesisAnalytics20180523CreateSnapshot,
    });
}
catch (ApiException<CreateSnapshotError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSnapshotOperationRequest](src/AmazonManagedApacheFlink/Requests/Snapshot/CreateSnapshotOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[CreateSnapshotError](src/AmazonManagedApacheFlink/Errors/CreateSnapshotError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteSnapshot(DeleteSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an enhanced snapshot. Snapshots are not scoped to an application, so you can delete a snapshot independently of the application that it was created from. This operation is asynchronous. The response returns the snapshot ARN with the DELETING status. To track the progress of the operation, use DescribeSnapshotOperation. You can delete a snapshot in the READY or FAILED status. If a snapshot operation, such as an export, uses the snapshot, Managed Service for Apache Flink waits for that operation to finish before it deletes the snapshot. For a snapshot in any other status, ResourceInUseException is returned.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Snapshot.DeleteSnapshot(new DeleteSnapshotOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteSnapshot.KinesisAnalytics20180523DeleteSnapshot,
    });
}
catch (ApiException<DeleteSnapshotError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSnapshotOperationRequest](src/AmazonManagedApacheFlink/Requests/Snapshot/DeleteSnapshotOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[DeleteSnapshotError](src/AmazonManagedApacheFlink/Errors/DeleteSnapshotError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeSnapshot(DescribeSnapshotRequest1 request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about an enhanced snapshot. To see a list of the snapshots in your account, use ListSnapshots.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Snapshot.DescribeSnapshot(new DescribeSnapshotRequest1
    {
        XAmzTarget = XAmzTargetDescribeSnapshot.KinesisAnalytics20180523DescribeSnapshot,
    });
}
catch (ApiException<DescribeSnapshotError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeSnapshotRequest1](src/AmazonManagedApacheFlink/Requests/Snapshot/DescribeSnapshotRequest1.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[DescribeSnapshotError](src/AmazonManagedApacheFlink/Errors/DescribeSnapshotError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ExportSnapshot(ExportSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Exports the data of an enhanced snapshot to an Amazon S3 location. Managed Service for Apache Flink assumes the IAM role that you specify in ExportDestinationConfiguration to write the snapshot data. The snapshot must be in the READY status. This operation is asynchronous. To track the progress of the export, use DescribeSnapshotOperation. A snapshot can have only one export in progress at a time. If an export of the snapshot is already in progress, LimitExceededException is returned. For more information, see Import and export.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Snapshot.ExportSnapshot(new ExportSnapshotOperationRequest
    {
        XAmzTarget = XAmzTargetExportSnapshot.KinesisAnalytics20180523ExportSnapshot,
    });
}
catch (ApiException<ExportSnapshotError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExportSnapshotOperationRequest](src/AmazonManagedApacheFlink/Requests/Snapshot/ExportSnapshotOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[ExportSnapshotError](src/AmazonManagedApacheFlink/Errors/ExportSnapshotError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ImportSnapshot(ImportSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Imports an Apache Flink savepoint from an Amazon S3 location as an enhanced snapshot. Managed Service for Apache Flink assumes the IAM role that you specify in ImportSourceConfiguration to read the savepoint data. This operation is asynchronous. The response returns the snapshot ARN with the CREATING status. To track the progress of the import, use DescribeSnapshotOperation. For more information, see Import and export.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Snapshot.ImportSnapshot(new ImportSnapshotOperationRequest
    {
        XAmzTarget = XAmzTargetImportSnapshot.KinesisAnalytics20180523ImportSnapshot,
    });
}
catch (ApiException<ImportSnapshotError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ImportSnapshotOperationRequest](src/AmazonManagedApacheFlink/Requests/Snapshot/ImportSnapshotOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[ImportSnapshotError](src/AmazonManagedApacheFlink/Errors/ImportSnapshotError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListSnapshots(ListSnapshotsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the enhanced snapshots in your account. Snapshots are not scoped to an application. To list the snapshots that were created from a specific application, use the SourceApplicationName parameter. You can specify only one of the following filters in a request: SourceApplicationName, SnapshotInitiator, SnapshotInitiatorOperation, or SnapshotStatus. If you specify more than one filter, InvalidArgumentException is returned. The results are sorted in descending order of snapshot creation timestamp. To get detailed information about a specific snapshot, use DescribeSnapshot.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Snapshot.ListSnapshots(new ListSnapshotsOperationRequest
    {
        XAmzTarget = XAmzTargetListSnapshots.KinesisAnalytics20180523ListSnapshots,
    });
}
catch (ApiException<ListSnapshotsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSnapshotsOperationRequest](src/AmazonManagedApacheFlink/Requests/Snapshot/ListSnapshotsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonManagedApacheFlink/Core/Exceptions/ApiException.cs)&lt;[ListSnapshotsError](src/AmazonManagedApacheFlink/Errors/ListSnapshotsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>


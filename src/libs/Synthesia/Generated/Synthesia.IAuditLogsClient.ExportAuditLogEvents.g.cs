#nullable enable

namespace Synthesia
{
    public partial interface IAuditLogsClient
    {
        /// <summary>
        /// Export audit log events as CSV<br/>
        /// Export audit log events for a workspace or organization as a CSV file.<br/>
        /// Exactly one of workspaceId or organizationId must be provided.<br/>
        /// Supports the same filtering options as the query endpoints:<br/>
        /// - Date range (Unix timestamps)<br/>
        /// - Multiple actions<br/>
        /// - Multiple actor IDs<br/>
        /// - Target ID<br/>
        /// **Export limits:**<br/>
        /// - Maximum 10,000 events per export<br/>
        /// - If more events match the filters, the export will be truncated<br/>
        /// - Truncated exports include "_TRUNCATED" in the filename<br/>
        /// **Example requests:**<br/>
        /// - Export all events for an organization:<br/>
        ///   {"organizationId": "12345678-1234-1234-1234-123456789abc"}<br/>
        /// - Export filtered events:<br/>
        ///   {"organizationId": "12345678-1234-1234-1234-123456789abc",<br/>
        ///    "startDate": 1704067200, "endDate": 1735689599,<br/>
        ///    "actions": ["billing.credits.consumed", "video.created"]}<br/>
        /// - Export by workspace with filters:<br/>
        ///   {"workspaceId": "12345678-1234-1234-1234-123456789abc",<br/>
        ///    "actorIds": ["user-123", "user-456"]}<br/>
        /// This endpoint is rate-limited and usage is tracked against your API quota.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Synthesia.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> ExportAuditLogEventsAsync(

            global::Synthesia.AuditLogsExportRequest request,
            global::Synthesia.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Export audit log events as CSV<br/>
        /// Export audit log events for a workspace or organization as a CSV file.<br/>
        /// Exactly one of workspaceId or organizationId must be provided.<br/>
        /// Supports the same filtering options as the query endpoints:<br/>
        /// - Date range (Unix timestamps)<br/>
        /// - Multiple actions<br/>
        /// - Multiple actor IDs<br/>
        /// - Target ID<br/>
        /// **Export limits:**<br/>
        /// - Maximum 10,000 events per export<br/>
        /// - If more events match the filters, the export will be truncated<br/>
        /// - Truncated exports include "_TRUNCATED" in the filename<br/>
        /// **Example requests:**<br/>
        /// - Export all events for an organization:<br/>
        ///   {"organizationId": "12345678-1234-1234-1234-123456789abc"}<br/>
        /// - Export filtered events:<br/>
        ///   {"organizationId": "12345678-1234-1234-1234-123456789abc",<br/>
        ///    "startDate": 1704067200, "endDate": 1735689599,<br/>
        ///    "actions": ["billing.credits.consumed", "video.created"]}<br/>
        /// - Export by workspace with filters:<br/>
        ///   {"workspaceId": "12345678-1234-1234-1234-123456789abc",<br/>
        ///    "actorIds": ["user-123", "user-456"]}<br/>
        /// This endpoint is rate-limited and usage is tracked against your API quota.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Synthesia.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> ExportAuditLogEventsAsStreamAsync(

            global::Synthesia.AuditLogsExportRequest request,
            global::Synthesia.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Export audit log events as CSV<br/>
        /// Export audit log events for a workspace or organization as a CSV file.<br/>
        /// Exactly one of workspaceId or organizationId must be provided.<br/>
        /// Supports the same filtering options as the query endpoints:<br/>
        /// - Date range (Unix timestamps)<br/>
        /// - Multiple actions<br/>
        /// - Multiple actor IDs<br/>
        /// - Target ID<br/>
        /// **Export limits:**<br/>
        /// - Maximum 10,000 events per export<br/>
        /// - If more events match the filters, the export will be truncated<br/>
        /// - Truncated exports include "_TRUNCATED" in the filename<br/>
        /// **Example requests:**<br/>
        /// - Export all events for an organization:<br/>
        ///   {"organizationId": "12345678-1234-1234-1234-123456789abc"}<br/>
        /// - Export filtered events:<br/>
        ///   {"organizationId": "12345678-1234-1234-1234-123456789abc",<br/>
        ///    "startDate": 1704067200, "endDate": 1735689599,<br/>
        ///    "actions": ["billing.credits.consumed", "video.created"]}<br/>
        /// - Export by workspace with filters:<br/>
        ///   {"workspaceId": "12345678-1234-1234-1234-123456789abc",<br/>
        ///    "actorIds": ["user-123", "user-456"]}<br/>
        /// This endpoint is rate-limited and usage is tracked against your API quota.
        /// </summary>
        /// <param name="request"></param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Synthesia.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Synthesia.AutoSDKHttpResponse<global::System.IO.Stream>> ExportAuditLogEventsAsStreamAsResponseAsync(

            global::Synthesia.AuditLogsExportRequest request,
            global::Synthesia.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Export audit log events as CSV<br/>
        /// Export audit log events for a workspace or organization as a CSV file.<br/>
        /// Exactly one of workspaceId or organizationId must be provided.<br/>
        /// Supports the same filtering options as the query endpoints:<br/>
        /// - Date range (Unix timestamps)<br/>
        /// - Multiple actions<br/>
        /// - Multiple actor IDs<br/>
        /// - Target ID<br/>
        /// **Export limits:**<br/>
        /// - Maximum 10,000 events per export<br/>
        /// - If more events match the filters, the export will be truncated<br/>
        /// - Truncated exports include "_TRUNCATED" in the filename<br/>
        /// **Example requests:**<br/>
        /// - Export all events for an organization:<br/>
        ///   {"organizationId": "12345678-1234-1234-1234-123456789abc"}<br/>
        /// - Export filtered events:<br/>
        ///   {"organizationId": "12345678-1234-1234-1234-123456789abc",<br/>
        ///    "startDate": 1704067200, "endDate": 1735689599,<br/>
        ///    "actions": ["billing.credits.consumed", "video.created"]}<br/>
        /// - Export by workspace with filters:<br/>
        ///   {"workspaceId": "12345678-1234-1234-1234-123456789abc",<br/>
        ///    "actorIds": ["user-123", "user-456"]}<br/>
        /// This endpoint is rate-limited and usage is tracked against your API quota.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::Synthesia.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> ExportAuditLogEventsWriteToAsync(

            global::Synthesia.AuditLogsExportRequest request,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::Synthesia.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Export audit log events as CSV<br/>
        /// Export audit log events for a workspace or organization as a CSV file.<br/>
        /// Exactly one of workspaceId or organizationId must be provided.<br/>
        /// Supports the same filtering options as the query endpoints:<br/>
        /// - Date range (Unix timestamps)<br/>
        /// - Multiple actions<br/>
        /// - Multiple actor IDs<br/>
        /// - Target ID<br/>
        /// **Export limits:**<br/>
        /// - Maximum 10,000 events per export<br/>
        /// - If more events match the filters, the export will be truncated<br/>
        /// - Truncated exports include "_TRUNCATED" in the filename<br/>
        /// **Example requests:**<br/>
        /// - Export all events for an organization:<br/>
        ///   {"organizationId": "12345678-1234-1234-1234-123456789abc"}<br/>
        /// - Export filtered events:<br/>
        ///   {"organizationId": "12345678-1234-1234-1234-123456789abc",<br/>
        ///    "startDate": 1704067200, "endDate": 1735689599,<br/>
        ///    "actions": ["billing.credits.consumed", "video.created"]}<br/>
        /// - Export by workspace with filters:<br/>
        ///   {"workspaceId": "12345678-1234-1234-1234-123456789abc",<br/>
        ///    "actorIds": ["user-123", "user-456"]}<br/>
        /// This endpoint is rate-limited and usage is tracked against your API quota.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Synthesia.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Synthesia.AutoSDKHttpResponse<byte[]>> ExportAuditLogEventsAsResponseAsync(

            global::Synthesia.AuditLogsExportRequest request,
            global::Synthesia.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Export audit log events as CSV<br/>
        /// Export audit log events for a workspace or organization as a CSV file.<br/>
        /// Exactly one of workspaceId or organizationId must be provided.<br/>
        /// Supports the same filtering options as the query endpoints:<br/>
        /// - Date range (Unix timestamps)<br/>
        /// - Multiple actions<br/>
        /// - Multiple actor IDs<br/>
        /// - Target ID<br/>
        /// **Export limits:**<br/>
        /// - Maximum 10,000 events per export<br/>
        /// - If more events match the filters, the export will be truncated<br/>
        /// - Truncated exports include "_TRUNCATED" in the filename<br/>
        /// **Example requests:**<br/>
        /// - Export all events for an organization:<br/>
        ///   {"organizationId": "12345678-1234-1234-1234-123456789abc"}<br/>
        /// - Export filtered events:<br/>
        ///   {"organizationId": "12345678-1234-1234-1234-123456789abc",<br/>
        ///    "startDate": 1704067200, "endDate": 1735689599,<br/>
        ///    "actions": ["billing.credits.consumed", "video.created"]}<br/>
        /// - Export by workspace with filters:<br/>
        ///   {"workspaceId": "12345678-1234-1234-1234-123456789abc",<br/>
        ///    "actorIds": ["user-123", "user-456"]}<br/>
        /// This endpoint is rate-limited and usage is tracked against your API quota.
        /// </summary>
        /// <param name="startDate">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="endDate">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="actions">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="actorIds">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="targetId">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="workspaceId">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="organizationId">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<byte[]> ExportAuditLogEventsAsync(
            int? startDate = default,
            int? endDate = default,
            global::System.Collections.Generic.IList<string>? actions = default,
            global::System.Collections.Generic.IList<string>? actorIds = default,
            string? targetId = default,
            global::System.Guid? workspaceId = default,
            global::System.Guid? organizationId = default,
            global::Synthesia.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}
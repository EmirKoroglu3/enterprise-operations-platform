using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EOP.Persistence.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class AddMicrosoft365IntegrationPlatform : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "microsoft_api_call_logs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider = table.Column<int>(type: "integer", nullable: false),
                    operation = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    http_status_code = table.Column<int>(type: "integer", nullable: false),
                    duration_ms = table.Column<int>(type: "integer", nullable: false),
                    error_message = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    called_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    created_by_id = table.Column<Guid>(type: "uuid", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_by_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    deleted_by_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_microsoft_api_call_logs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "microsoft_mail_queue",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    to_address = table.Column<string>(type: "character varying(320)", maxLength: 320, nullable: false),
                    cc_addresses = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    subject = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    body_html = table.Column<string>(type: "text", nullable: false),
                    template_code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    attachment_json = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<int>(type: "integer", nullable: false),
                    retry_count = table.Column<int>(type: "integer", nullable: false),
                    error_message = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    sent_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    sender_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    created_by_id = table.Column<Guid>(type: "uuid", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_by_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    deleted_by_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_microsoft_mail_queue", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "microsoft_onedrive_folder_links",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    eop_folder_id = table.Column<Guid>(type: "uuid", nullable: true),
                    one_drive_item_id = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    one_drive_drive_id = table.Column<string>(type: "text", nullable: true),
                    path = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    last_synced_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    created_by_id = table.Column<Guid>(type: "uuid", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_by_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    deleted_by_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_microsoft_onedrive_folder_links", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "microsoft_outlook_event_links",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    meeting_id = table.Column<Guid>(type: "uuid", nullable: false),
                    outlook_event_id = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    outlook_calendar_id = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    last_synced_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    created_by_id = table.Column<Guid>(type: "uuid", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_by_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    deleted_by_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_microsoft_outlook_event_links", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "microsoft_provider_health",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    message = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    checked_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    failed_calls_last_hour = table.Column<int>(type: "integer", nullable: false),
                    token_expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    last_sync_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    created_by_id = table.Column<Guid>(type: "uuid", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_by_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    deleted_by_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_microsoft_provider_health", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "microsoft_sharepoint_item_links",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    stored_file_id = table.Column<Guid>(type: "uuid", nullable: false),
                    share_point_item_id = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    share_point_drive_id = table.Column<string>(type: "text", nullable: true),
                    share_point_site_id = table.Column<string>(type: "text", nullable: true),
                    last_synced_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    created_by_id = table.Column<Guid>(type: "uuid", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_by_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    deleted_by_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_microsoft_sharepoint_item_links", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "microsoft_sync_jobs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider = table.Column<int>(type: "integer", nullable: false),
                    sync_type = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    background_job_execution_id = table.Column<Guid>(type: "uuid", nullable: true),
                    payload_json = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    result_json = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    error_message = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    started_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    completed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    items_processed = table.Column<int>(type: "integer", nullable: false),
                    items_failed = table.Column<int>(type: "integer", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    created_by_id = table.Column<Guid>(type: "uuid", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_by_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    deleted_by_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_microsoft_sync_jobs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "microsoft_tenant_registrations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    microsoft_tenant_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    client_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    encrypted_client_secret = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    redirect_uri = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    graph_scopes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    is_enabled = table.Column<bool>(type: "boolean", nullable: false),
                    teams_enabled = table.Column<bool>(type: "boolean", nullable: false),
                    outlook_enabled = table.Column<bool>(type: "boolean", nullable: false),
                    exchange_enabled = table.Column<bool>(type: "boolean", nullable: false),
                    share_point_enabled = table.Column<bool>(type: "boolean", nullable: false),
                    one_drive_enabled = table.Column<bool>(type: "boolean", nullable: false),
                    share_point_site_url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    one_drive_drive_id = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    last_health_check_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    created_by_id = table.Column<Guid>(type: "uuid", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_by_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    deleted_by_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_microsoft_tenant_registrations", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "microsoft_user_connections",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    microsoft_user_id = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    microsoft_user_principal_name = table.Column<string>(type: "character varying(320)", maxLength: 320, nullable: false),
                    encrypted_access_token = table.Column<string>(type: "character varying(8000)", maxLength: 8000, nullable: false),
                    encrypted_refresh_token = table.Column<string>(type: "character varying(8000)", maxLength: 8000, nullable: false),
                    access_token_expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    is_default = table.Column<bool>(type: "boolean", nullable: false),
                    scopes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    last_error = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    connected_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    disconnected_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    created_by_id = table.Column<Guid>(type: "uuid", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_by_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    deleted_by_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_microsoft_user_connections", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_microsoft_api_call_logs_tenant_id",
                table: "microsoft_api_call_logs",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_microsoft_api_call_logs_tenant_id_called_at",
                table: "microsoft_api_call_logs",
                columns: new[] { "tenant_id", "called_at" });

            migrationBuilder.CreateIndex(
                name: "ix_microsoft_mail_queue_tenant_id",
                table: "microsoft_mail_queue",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_microsoft_mail_queue_tenant_id_status",
                table: "microsoft_mail_queue",
                columns: new[] { "tenant_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_microsoft_onedrive_folder_links_tenant_id",
                table: "microsoft_onedrive_folder_links",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_microsoft_onedrive_folder_links_tenant_id_eop_folder_id",
                table: "microsoft_onedrive_folder_links",
                columns: new[] { "tenant_id", "eop_folder_id" });

            migrationBuilder.CreateIndex(
                name: "ix_microsoft_outlook_event_links_tenant_id",
                table: "microsoft_outlook_event_links",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_microsoft_outlook_event_links_tenant_id_meeting_id",
                table: "microsoft_outlook_event_links",
                columns: new[] { "tenant_id", "meeting_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_microsoft_provider_health_tenant_id",
                table: "microsoft_provider_health",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_microsoft_provider_health_tenant_id_provider",
                table: "microsoft_provider_health",
                columns: new[] { "tenant_id", "provider" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_microsoft_sharepoint_item_links_tenant_id",
                table: "microsoft_sharepoint_item_links",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_microsoft_sharepoint_item_links_tenant_id_stored_file_id",
                table: "microsoft_sharepoint_item_links",
                columns: new[] { "tenant_id", "stored_file_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_microsoft_sync_jobs_tenant_id",
                table: "microsoft_sync_jobs",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_microsoft_sync_jobs_tenant_id_provider_status",
                table: "microsoft_sync_jobs",
                columns: new[] { "tenant_id", "provider", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_microsoft_tenant_registrations_tenant_id",
                table: "microsoft_tenant_registrations",
                column: "tenant_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_microsoft_user_connections_tenant_id",
                table: "microsoft_user_connections",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_microsoft_user_connections_tenant_id_user_id_microsoft_user",
                table: "microsoft_user_connections",
                columns: new[] { "tenant_id", "user_id", "microsoft_user_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "microsoft_api_call_logs");

            migrationBuilder.DropTable(
                name: "microsoft_mail_queue");

            migrationBuilder.DropTable(
                name: "microsoft_onedrive_folder_links");

            migrationBuilder.DropTable(
                name: "microsoft_outlook_event_links");

            migrationBuilder.DropTable(
                name: "microsoft_provider_health");

            migrationBuilder.DropTable(
                name: "microsoft_sharepoint_item_links");

            migrationBuilder.DropTable(
                name: "microsoft_sync_jobs");

            migrationBuilder.DropTable(
                name: "microsoft_tenant_registrations");

            migrationBuilder.DropTable(
                name: "microsoft_user_connections");
        }
    }
}

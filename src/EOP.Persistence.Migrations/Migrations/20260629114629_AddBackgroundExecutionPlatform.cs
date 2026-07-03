using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EOP.Persistence.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class AddBackgroundExecutionPlatform : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "background_job_dead_letter_items",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    execution_id = table.Column<Guid>(type: "uuid", nullable: false),
                    handler_key = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    payload_json = table.Column<string>(type: "jsonb", nullable: true),
                    correlation_id = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    error_message = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    error_details_json = table.Column<string>(type: "jsonb", nullable: true),
                    attempt_count = table.Column<int>(type: "integer", nullable: false),
                    dead_lettered_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    original_scheduled_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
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
                    table.PrimaryKey("pk_background_job_dead_letter_items", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "background_job_definitions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    handler_key = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    default_payload_json = table.Column<string>(type: "jsonb", nullable: true),
                    status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    default_schedule_type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    default_retry_policy_id = table.Column<Guid>(type: "uuid", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("pk_background_job_definitions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "background_job_executions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    job_definition_id = table.Column<Guid>(type: "uuid", nullable: true),
                    schedule_id = table.Column<Guid>(type: "uuid", nullable: true),
                    handler_key = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    payload_json = table.Column<string>(type: "jsonb", nullable: true),
                    state = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    schedule_type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    source_type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    retry_policy_id = table.Column<Guid>(type: "uuid", nullable: true),
                    attempt_count = table.Column<int>(type: "integer", nullable: false),
                    max_attempts = table.Column<int>(type: "integer", nullable: false),
                    correlation_id = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    external_job_id = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    last_error_message = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    last_error_details_json = table.Column<string>(type: "jsonb", nullable: true),
                    scheduled_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    started_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    completed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    next_retry_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("pk_background_job_executions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "background_job_retry_policies",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    max_attempts = table.Column<int>(type: "integer", nullable: false),
                    backoff_type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    initial_delay_seconds = table.Column<int>(type: "integer", nullable: false),
                    max_delay_seconds = table.Column<int>(type: "integer", nullable: false),
                    backoff_multiplier = table.Column<double>(type: "double precision", precision: 8, scale: 2, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("pk_background_job_retry_policies", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "background_job_schedules",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    job_definition_id = table.Column<Guid>(type: "uuid", nullable: false),
                    schedule_type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    interval = table.Column<TimeSpan>(type: "interval", nullable: true),
                    cron_expression = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    time_zone_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    start_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    end_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    next_run_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    external_recurring_job_id = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    payload_json = table.Column<string>(type: "jsonb", nullable: true),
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
                    table.PrimaryKey("pk_background_job_schedules", x => x.id);
                    table.ForeignKey(
                        name: "fk_background_job_schedules_background_job_definitions_job_def",
                        column: x => x.job_definition_id,
                        principalTable: "background_job_definitions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "background_job_execution_attempts",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    execution_id = table.Column<Guid>(type: "uuid", nullable: false),
                    attempt_number = table.Column<int>(type: "integer", nullable: false),
                    state = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    error_message = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    started_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    completed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("pk_background_job_execution_attempts", x => x.id);
                    table.ForeignKey(
                        name: "fk_background_job_execution_attempts_background_job_executions",
                        column: x => x.execution_id,
                        principalTable: "background_job_executions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_background_job_dead_letter_items_tenant_id",
                table: "background_job_dead_letter_items",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_background_job_dead_letter_items_tenant_id_dead_lettered_at",
                table: "background_job_dead_letter_items",
                columns: new[] { "tenant_id", "dead_lettered_at" });

            migrationBuilder.CreateIndex(
                name: "ix_background_job_dead_letter_items_tenant_id_execution_id",
                table: "background_job_dead_letter_items",
                columns: new[] { "tenant_id", "execution_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_background_job_dead_letter_items_tenant_id_handler_key",
                table: "background_job_dead_letter_items",
                columns: new[] { "tenant_id", "handler_key" });

            migrationBuilder.CreateIndex(
                name: "ix_background_job_definitions_tenant_id",
                table: "background_job_definitions",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_background_job_definitions_tenant_id_code",
                table: "background_job_definitions",
                columns: new[] { "tenant_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_background_job_definitions_tenant_id_handler_key",
                table: "background_job_definitions",
                columns: new[] { "tenant_id", "handler_key" });

            migrationBuilder.CreateIndex(
                name: "ix_background_job_definitions_tenant_id_status",
                table: "background_job_definitions",
                columns: new[] { "tenant_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_background_job_execution_attempts_execution_id",
                table: "background_job_execution_attempts",
                column: "execution_id");

            migrationBuilder.CreateIndex(
                name: "ix_background_job_execution_attempts_tenant_id",
                table: "background_job_execution_attempts",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_background_job_execution_attempts_tenant_id_execution_id_at",
                table: "background_job_execution_attempts",
                columns: new[] { "tenant_id", "execution_id", "attempt_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_background_job_executions_external_job_id",
                table: "background_job_executions",
                column: "external_job_id");

            migrationBuilder.CreateIndex(
                name: "ix_background_job_executions_tenant_id",
                table: "background_job_executions",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_background_job_executions_tenant_id_correlation_id",
                table: "background_job_executions",
                columns: new[] { "tenant_id", "correlation_id" });

            migrationBuilder.CreateIndex(
                name: "ix_background_job_executions_tenant_id_handler_key",
                table: "background_job_executions",
                columns: new[] { "tenant_id", "handler_key" });

            migrationBuilder.CreateIndex(
                name: "ix_background_job_executions_tenant_id_job_definition_id",
                table: "background_job_executions",
                columns: new[] { "tenant_id", "job_definition_id" });

            migrationBuilder.CreateIndex(
                name: "ix_background_job_executions_tenant_id_next_retry_at",
                table: "background_job_executions",
                columns: new[] { "tenant_id", "next_retry_at" });

            migrationBuilder.CreateIndex(
                name: "ix_background_job_executions_tenant_id_scheduled_at",
                table: "background_job_executions",
                columns: new[] { "tenant_id", "scheduled_at" });

            migrationBuilder.CreateIndex(
                name: "ix_background_job_executions_tenant_id_state",
                table: "background_job_executions",
                columns: new[] { "tenant_id", "state" });

            migrationBuilder.CreateIndex(
                name: "ix_background_job_retry_policies_tenant_id",
                table: "background_job_retry_policies",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_background_job_retry_policies_tenant_id_name",
                table: "background_job_retry_policies",
                columns: new[] { "tenant_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_background_job_schedules_external_recurring_job_id",
                table: "background_job_schedules",
                column: "external_recurring_job_id");

            migrationBuilder.CreateIndex(
                name: "ix_background_job_schedules_job_definition_id",
                table: "background_job_schedules",
                column: "job_definition_id");

            migrationBuilder.CreateIndex(
                name: "ix_background_job_schedules_tenant_id",
                table: "background_job_schedules",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_background_job_schedules_tenant_id_is_active_next_run_at",
                table: "background_job_schedules",
                columns: new[] { "tenant_id", "is_active", "next_run_at" });

            migrationBuilder.CreateIndex(
                name: "ix_background_job_schedules_tenant_id_job_definition_id",
                table: "background_job_schedules",
                columns: new[] { "tenant_id", "job_definition_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "background_job_dead_letter_items");

            migrationBuilder.DropTable(
                name: "background_job_execution_attempts");

            migrationBuilder.DropTable(
                name: "background_job_retry_policies");

            migrationBuilder.DropTable(
                name: "background_job_schedules");

            migrationBuilder.DropTable(
                name: "background_job_executions");

            migrationBuilder.DropTable(
                name: "background_job_definitions");
        }
    }
}

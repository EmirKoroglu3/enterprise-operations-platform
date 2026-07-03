using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EOP.Persistence.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class AddVisualWorkflowDesigner : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "company_id",
                table: "workflow_templates",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "department_id",
                table: "workflow_templates",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "graph_json",
                table: "workflow_templates",
                type: "character varying(32000)",
                maxLength: 32000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_system",
                table: "workflow_templates",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "scope",
                table: "workflow_templates",
                type: "character varying(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "source_workflow_definition_id",
                table: "workflow_templates",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "height",
                table: "workflow_nodes",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "position_x",
                table: "workflow_nodes",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "position_y",
                table: "workflow_nodes",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "width",
                table: "workflow_nodes",
                type: "double precision",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "workflow_designer_snapshots",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    workflow_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_number = table.Column<int>(type: "integer", nullable: false),
                    graph_json = table.Column<string>(type: "character varying(64000)", maxLength: 64000, nullable: false),
                    change_summary = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    is_auto_save = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("pk_workflow_designer_snapshots", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "workflow_simulation_sessions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    workflow_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    current_step_index = table.Column<int>(type: "integer", nullable: false),
                    timeline_json = table.Column<string>(type: "character varying(32000)", maxLength: 32000, nullable: false),
                    started_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("pk_workflow_simulation_sessions", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_workflow_templates_tenant_id_scope",
                table: "workflow_templates",
                columns: new[] { "tenant_id", "scope" });

            migrationBuilder.CreateIndex(
                name: "ix_workflow_designer_snapshots_tenant_id",
                table: "workflow_designer_snapshots",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_workflow_designer_snapshots_tenant_id_workflow_version_id_r",
                table: "workflow_designer_snapshots",
                columns: new[] { "tenant_id", "workflow_version_id", "revision_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_workflow_simulation_sessions_tenant_id",
                table: "workflow_simulation_sessions",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_workflow_simulation_sessions_tenant_id_workflow_version_id_",
                table: "workflow_simulation_sessions",
                columns: new[] { "tenant_id", "workflow_version_id", "status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "workflow_designer_snapshots");

            migrationBuilder.DropTable(
                name: "workflow_simulation_sessions");

            migrationBuilder.DropIndex(
                name: "ix_workflow_templates_tenant_id_scope",
                table: "workflow_templates");

            migrationBuilder.DropColumn(
                name: "company_id",
                table: "workflow_templates");

            migrationBuilder.DropColumn(
                name: "department_id",
                table: "workflow_templates");

            migrationBuilder.DropColumn(
                name: "graph_json",
                table: "workflow_templates");

            migrationBuilder.DropColumn(
                name: "is_system",
                table: "workflow_templates");

            migrationBuilder.DropColumn(
                name: "scope",
                table: "workflow_templates");

            migrationBuilder.DropColumn(
                name: "source_workflow_definition_id",
                table: "workflow_templates");

            migrationBuilder.DropColumn(
                name: "height",
                table: "workflow_nodes");

            migrationBuilder.DropColumn(
                name: "position_x",
                table: "workflow_nodes");

            migrationBuilder.DropColumn(
                name: "position_y",
                table: "workflow_nodes");

            migrationBuilder.DropColumn(
                name: "width",
                table: "workflow_nodes");
        }
    }
}

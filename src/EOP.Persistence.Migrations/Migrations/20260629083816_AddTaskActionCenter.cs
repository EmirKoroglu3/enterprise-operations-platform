using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EOP.Persistence.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class AddTaskActionCenter : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "task_id",
                table: "pending_action_items",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "work_task_categories",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    color = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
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
                    table.PrimaryKey("pk_work_task_categories", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "work_task_change_history",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    task_id = table.Column<Guid>(type: "uuid", nullable: false),
                    field_name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    old_value = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    new_value = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    changed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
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
                    table.PrimaryKey("pk_work_task_change_history", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "work_task_kanban_columns",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    mapped_status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    order_index = table.Column<int>(type: "integer", nullable: false),
                    swimlane_key = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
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
                    table.PrimaryKey("pk_work_task_kanban_columns", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "work_task_sla_policies",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    warning_hours_before_due = table.Column<int>(type: "integer", nullable: false),
                    escalation_hours_after_due = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("pk_work_task_sla_policies", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "work_task_tags",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    color = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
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
                    table.PrimaryKey("pk_work_task_tags", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "work_task_templates",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    type_id = table.Column<Guid>(type: "uuid", nullable: true),
                    category_id = table.Column<Guid>(type: "uuid", nullable: true),
                    default_priority = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    default_estimated_hours = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    checklist_json = table.Column<string>(type: "character varying(8000)", maxLength: 8000, nullable: true),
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
                    table.PrimaryKey("pk_work_task_templates", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "work_task_types",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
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
                    table.PrimaryKey("pk_work_task_types", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "work_task_workflow_integration_points",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    task_id = table.Column<Guid>(type: "uuid", nullable: false),
                    integration_key = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    payload_json = table.Column<string>(type: "character varying(8000)", maxLength: 8000, nullable: true),
                    is_enabled = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("pk_work_task_workflow_integration_points", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "work_tasks",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    title = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    description = table.Column<string>(type: "character varying(8000)", maxLength: 8000, nullable: true),
                    status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    priority = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    source = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    parent_task_id = table.Column<Guid>(type: "uuid", nullable: true),
                    type_id = table.Column<Guid>(type: "uuid", nullable: true),
                    category_id = table.Column<Guid>(type: "uuid", nullable: true),
                    template_id = table.Column<Guid>(type: "uuid", nullable: true),
                    kanban_column_id = table.Column<Guid>(type: "uuid", nullable: true),
                    kanban_order_index = table.Column<int>(type: "integer", nullable: false),
                    responsible_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    responsible_department_id = table.Column<Guid>(type: "uuid", nullable: true),
                    responsible_team_id = table.Column<Guid>(type: "uuid", nullable: true),
                    start_date = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    due_date = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    planned_hours = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    estimated_hours = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    actual_hours = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    remaining_hours = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    progress_percent = table.Column<int>(type: "integer", nullable: false),
                    sla_policy_id = table.Column<Guid>(type: "uuid", nullable: true),
                    is_overdue = table.Column<bool>(type: "boolean", nullable: false),
                    escalation_level = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    reminder_date = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    completed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    related_meeting_id = table.Column<Guid>(type: "uuid", nullable: true),
                    related_agenda_item_id = table.Column<Guid>(type: "uuid", nullable: true),
                    related_minutes_section_id = table.Column<Guid>(type: "uuid", nullable: true),
                    related_discussion_item_id = table.Column<Guid>(type: "uuid", nullable: true),
                    related_decision_id = table.Column<Guid>(type: "uuid", nullable: true),
                    pending_action_item_id = table.Column<Guid>(type: "uuid", nullable: true),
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
                    table.PrimaryKey("pk_work_tasks", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "work_task_activity_events",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    task_id = table.Column<Guid>(type: "uuid", nullable: false),
                    activity_type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    actor_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    message = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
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
                    table.PrimaryKey("pk_work_task_activity_events", x => x.id);
                    table.ForeignKey(
                        name: "fk_work_task_activity_events_work_tasks_task_id",
                        column: x => x.task_id,
                        principalTable: "work_tasks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "work_task_assignees",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    task_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    role = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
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
                    table.PrimaryKey("pk_work_task_assignees", x => x.id);
                    table.ForeignKey(
                        name: "fk_work_task_assignees_work_tasks_task_id",
                        column: x => x.task_id,
                        principalTable: "work_tasks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "work_task_attachments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    task_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    url = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    storage_key = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("pk_work_task_attachments", x => x.id);
                    table.ForeignKey(
                        name: "fk_work_task_attachments_work_tasks_task_id",
                        column: x => x.task_id,
                        principalTable: "work_tasks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "work_task_checklist_items",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    task_id = table.Column<Guid>(type: "uuid", nullable: false),
                    title = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    is_completed = table.Column<bool>(type: "boolean", nullable: false),
                    order_index = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("pk_work_task_checklist_items", x => x.id);
                    table.ForeignKey(
                        name: "fk_work_task_checklist_items_work_tasks_task_id",
                        column: x => x.task_id,
                        principalTable: "work_tasks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "work_task_comments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    task_id = table.Column<Guid>(type: "uuid", nullable: false),
                    content = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    mentioned_user_id = table.Column<Guid>(type: "uuid", nullable: true),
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
                    table.PrimaryKey("pk_work_task_comments", x => x.id);
                    table.ForeignKey(
                        name: "fk_work_task_comments_work_tasks_task_id",
                        column: x => x.task_id,
                        principalTable: "work_tasks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "work_task_dependencies",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    task_id = table.Column<Guid>(type: "uuid", nullable: false),
                    related_task_id = table.Column<Guid>(type: "uuid", nullable: false),
                    dependency_type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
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
                    table.PrimaryKey("pk_work_task_dependencies", x => x.id);
                    table.ForeignKey(
                        name: "fk_work_task_dependencies_work_tasks_task_id",
                        column: x => x.task_id,
                        principalTable: "work_tasks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "work_task_document_links",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    task_id = table.Column<Guid>(type: "uuid", nullable: false),
                    meeting_document_id = table.Column<Guid>(type: "uuid", nullable: false),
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
                    table.PrimaryKey("pk_work_task_document_links", x => x.id);
                    table.ForeignKey(
                        name: "fk_work_task_document_links_work_tasks_task_id",
                        column: x => x.task_id,
                        principalTable: "work_tasks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "work_task_linked_objects",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    task_id = table.Column<Guid>(type: "uuid", nullable: false),
                    object_type = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    object_id = table.Column<Guid>(type: "uuid", nullable: false),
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
                    table.PrimaryKey("pk_work_task_linked_objects", x => x.id);
                    table.ForeignKey(
                        name: "fk_work_task_linked_objects_work_tasks_task_id",
                        column: x => x.task_id,
                        principalTable: "work_tasks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "work_task_tag_assignments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    task_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tag_id = table.Column<Guid>(type: "uuid", nullable: false),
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
                    table.PrimaryKey("pk_work_task_tag_assignments", x => x.id);
                    table.ForeignKey(
                        name: "fk_work_task_tag_assignments_work_tasks_task_id",
                        column: x => x.task_id,
                        principalTable: "work_tasks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_pending_action_items_tenant_id_task_id",
                table: "pending_action_items",
                columns: new[] { "tenant_id", "task_id" });

            migrationBuilder.CreateIndex(
                name: "ix_work_task_activity_events_task_id",
                table: "work_task_activity_events",
                column: "task_id");

            migrationBuilder.CreateIndex(
                name: "ix_work_task_activity_events_tenant_id",
                table: "work_task_activity_events",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_work_task_activity_events_tenant_id_task_id_occurred_at",
                table: "work_task_activity_events",
                columns: new[] { "tenant_id", "task_id", "occurred_at" });

            migrationBuilder.CreateIndex(
                name: "ix_work_task_assignees_task_id_user_id_role",
                table: "work_task_assignees",
                columns: new[] { "task_id", "user_id", "role" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_work_task_assignees_tenant_id",
                table: "work_task_assignees",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_work_task_assignees_tenant_id_user_id",
                table: "work_task_assignees",
                columns: new[] { "tenant_id", "user_id" });

            migrationBuilder.CreateIndex(
                name: "ix_work_task_attachments_task_id",
                table: "work_task_attachments",
                column: "task_id");

            migrationBuilder.CreateIndex(
                name: "ix_work_task_attachments_tenant_id",
                table: "work_task_attachments",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_work_task_attachments_tenant_id_task_id",
                table: "work_task_attachments",
                columns: new[] { "tenant_id", "task_id" });

            migrationBuilder.CreateIndex(
                name: "ix_work_task_categories_tenant_id",
                table: "work_task_categories",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_work_task_categories_tenant_id_name",
                table: "work_task_categories",
                columns: new[] { "tenant_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_work_task_change_history_tenant_id",
                table: "work_task_change_history",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_work_task_change_history_tenant_id_task_id_changed_at",
                table: "work_task_change_history",
                columns: new[] { "tenant_id", "task_id", "changed_at" });

            migrationBuilder.CreateIndex(
                name: "ix_work_task_checklist_items_task_id_order_index",
                table: "work_task_checklist_items",
                columns: new[] { "task_id", "order_index" });

            migrationBuilder.CreateIndex(
                name: "ix_work_task_checklist_items_tenant_id",
                table: "work_task_checklist_items",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_work_task_comments_task_id",
                table: "work_task_comments",
                column: "task_id");

            migrationBuilder.CreateIndex(
                name: "ix_work_task_comments_tenant_id",
                table: "work_task_comments",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_work_task_comments_tenant_id_task_id_created_at",
                table: "work_task_comments",
                columns: new[] { "tenant_id", "task_id", "created_at" });

            migrationBuilder.CreateIndex(
                name: "ix_work_task_dependencies_task_id_related_task_id_dependency_t",
                table: "work_task_dependencies",
                columns: new[] { "task_id", "related_task_id", "dependency_type" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_work_task_dependencies_tenant_id",
                table: "work_task_dependencies",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_work_task_dependencies_tenant_id_related_task_id",
                table: "work_task_dependencies",
                columns: new[] { "tenant_id", "related_task_id" });

            migrationBuilder.CreateIndex(
                name: "ix_work_task_document_links_task_id_meeting_document_id",
                table: "work_task_document_links",
                columns: new[] { "task_id", "meeting_document_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_work_task_document_links_tenant_id",
                table: "work_task_document_links",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_work_task_kanban_columns_tenant_id",
                table: "work_task_kanban_columns",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_work_task_kanban_columns_tenant_id_order_index",
                table: "work_task_kanban_columns",
                columns: new[] { "tenant_id", "order_index" });

            migrationBuilder.CreateIndex(
                name: "ix_work_task_kanban_columns_tenant_id_swimlane_key_order_index",
                table: "work_task_kanban_columns",
                columns: new[] { "tenant_id", "swimlane_key", "order_index" });

            migrationBuilder.CreateIndex(
                name: "ix_work_task_linked_objects_task_id_object_type_object_id",
                table: "work_task_linked_objects",
                columns: new[] { "task_id", "object_type", "object_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_work_task_linked_objects_tenant_id",
                table: "work_task_linked_objects",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_work_task_sla_policies_tenant_id",
                table: "work_task_sla_policies",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_work_task_sla_policies_tenant_id_name",
                table: "work_task_sla_policies",
                columns: new[] { "tenant_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_work_task_tag_assignments_task_id_tag_id",
                table: "work_task_tag_assignments",
                columns: new[] { "task_id", "tag_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_work_task_tag_assignments_tenant_id",
                table: "work_task_tag_assignments",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_work_task_tags_tenant_id",
                table: "work_task_tags",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_work_task_tags_tenant_id_name",
                table: "work_task_tags",
                columns: new[] { "tenant_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_work_task_templates_tenant_id",
                table: "work_task_templates",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_work_task_templates_tenant_id_name",
                table: "work_task_templates",
                columns: new[] { "tenant_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_work_task_types_tenant_id",
                table: "work_task_types",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_work_task_types_tenant_id_name",
                table: "work_task_types",
                columns: new[] { "tenant_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_work_task_workflow_integration_points_tenant_id",
                table: "work_task_workflow_integration_points",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_work_task_workflow_integration_points_tenant_id_task_id_int",
                table: "work_task_workflow_integration_points",
                columns: new[] { "tenant_id", "task_id", "integration_key" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_work_tasks_tenant_id",
                table: "work_tasks",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_work_tasks_tenant_id_due_date",
                table: "work_tasks",
                columns: new[] { "tenant_id", "due_date" });

            migrationBuilder.CreateIndex(
                name: "ix_work_tasks_tenant_id_kanban_column_id_kanban_order_index",
                table: "work_tasks",
                columns: new[] { "tenant_id", "kanban_column_id", "kanban_order_index" });

            migrationBuilder.CreateIndex(
                name: "ix_work_tasks_tenant_id_parent_task_id",
                table: "work_tasks",
                columns: new[] { "tenant_id", "parent_task_id" });

            migrationBuilder.CreateIndex(
                name: "ix_work_tasks_tenant_id_pending_action_item_id",
                table: "work_tasks",
                columns: new[] { "tenant_id", "pending_action_item_id" });

            migrationBuilder.CreateIndex(
                name: "ix_work_tasks_tenant_id_related_meeting_id",
                table: "work_tasks",
                columns: new[] { "tenant_id", "related_meeting_id" });

            migrationBuilder.CreateIndex(
                name: "ix_work_tasks_tenant_id_responsible_department_id",
                table: "work_tasks",
                columns: new[] { "tenant_id", "responsible_department_id" });

            migrationBuilder.CreateIndex(
                name: "ix_work_tasks_tenant_id_responsible_team_id",
                table: "work_tasks",
                columns: new[] { "tenant_id", "responsible_team_id" });

            migrationBuilder.CreateIndex(
                name: "ix_work_tasks_tenant_id_responsible_user_id",
                table: "work_tasks",
                columns: new[] { "tenant_id", "responsible_user_id" });

            migrationBuilder.CreateIndex(
                name: "ix_work_tasks_tenant_id_status",
                table: "work_tasks",
                columns: new[] { "tenant_id", "status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "work_task_activity_events");

            migrationBuilder.DropTable(
                name: "work_task_assignees");

            migrationBuilder.DropTable(
                name: "work_task_attachments");

            migrationBuilder.DropTable(
                name: "work_task_categories");

            migrationBuilder.DropTable(
                name: "work_task_change_history");

            migrationBuilder.DropTable(
                name: "work_task_checklist_items");

            migrationBuilder.DropTable(
                name: "work_task_comments");

            migrationBuilder.DropTable(
                name: "work_task_dependencies");

            migrationBuilder.DropTable(
                name: "work_task_document_links");

            migrationBuilder.DropTable(
                name: "work_task_kanban_columns");

            migrationBuilder.DropTable(
                name: "work_task_linked_objects");

            migrationBuilder.DropTable(
                name: "work_task_sla_policies");

            migrationBuilder.DropTable(
                name: "work_task_tag_assignments");

            migrationBuilder.DropTable(
                name: "work_task_tags");

            migrationBuilder.DropTable(
                name: "work_task_templates");

            migrationBuilder.DropTable(
                name: "work_task_types");

            migrationBuilder.DropTable(
                name: "work_task_workflow_integration_points");

            migrationBuilder.DropTable(
                name: "work_tasks");

            migrationBuilder.DropIndex(
                name: "ix_pending_action_items_tenant_id_task_id",
                table: "pending_action_items");

            migrationBuilder.DropColumn(
                name: "task_id",
                table: "pending_action_items");
        }
    }
}

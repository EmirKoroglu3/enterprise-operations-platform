using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EOP.Persistence.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class AddDecisionManagementPlatform : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "decision_id",
                table: "pending_decisions",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "decision_id",
                table: "pending_action_items",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "decision_categories",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("pk_decision_categories", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "decision_types",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("pk_decision_types", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "decisions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    title = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    summary = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    business_justification = table.Column<string>(type: "character varying(8000)", maxLength: 8000, nullable: true),
                    expected_benefits = table.Column<string>(type: "character varying(8000)", maxLength: 8000, nullable: true),
                    risks = table.Column<string>(type: "character varying(8000)", maxLength: 8000, nullable: true),
                    cost = table.Column<decimal>(type: "numeric", nullable: true),
                    budget = table.Column<decimal>(type: "numeric", nullable: true),
                    business_impact = table.Column<string>(type: "character varying(8000)", maxLength: 8000, nullable: true),
                    technical_impact = table.Column<string>(type: "character varying(8000)", maxLength: 8000, nullable: true),
                    due_date = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    review_date = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    priority = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    approval_mode = table.Column<string>(type: "character varying(48)", maxLength: 48, nullable: false),
                    owner_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    sponsor_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    responsible_department_id = table.Column<Guid>(type: "uuid", nullable: true),
                    committee_id = table.Column<Guid>(type: "uuid", nullable: true),
                    related_meeting_id = table.Column<Guid>(type: "uuid", nullable: true),
                    related_agenda_item_id = table.Column<Guid>(type: "uuid", nullable: true),
                    related_minutes_section_id = table.Column<Guid>(type: "uuid", nullable: true),
                    related_discussion_item_id = table.Column<Guid>(type: "uuid", nullable: true),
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
                    table.PrimaryKey("pk_decisions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "decision_approval_records",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    decision_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    approver_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_approved = table.Column<bool>(type: "boolean", nullable: false),
                    note = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_decision_approval_records", x => x.id);
                    table.ForeignKey(
                        name: "fk_decision_approval_records_decisions_decision_id",
                        column: x => x.decision_id,
                        principalTable: "decisions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "decision_approval_steps",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    decision_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    level = table.Column<int>(type: "integer", nullable: false),
                    parallel_group = table.Column<int>(type: "integer", nullable: false),
                    approver_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_decision_approval_steps", x => x.id);
                    table.ForeignKey(
                        name: "fk_decision_approval_steps_decisions_decision_id",
                        column: x => x.decision_id,
                        principalTable: "decisions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "decision_audit_events",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    decision_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    action = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    actor_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    message = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_decision_audit_events", x => x.id);
                    table.ForeignKey(
                        name: "fk_decision_audit_events_decisions_decision_id",
                        column: x => x.decision_id,
                        principalTable: "decisions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "decision_document_links",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    decision_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    meeting_document_id = table.Column<Guid>(type: "uuid", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_decision_document_links", x => x.id);
                    table.ForeignKey(
                        name: "fk_decision_document_links_decisions_decision_id",
                        column: x => x.decision_id,
                        principalTable: "decisions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "decision_linked_objects",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    decision_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    object_type = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    object_id = table.Column<Guid>(type: "uuid", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_decision_linked_objects", x => x.id);
                    table.ForeignKey(
                        name: "fk_decision_linked_objects_decisions_decision_id",
                        column: x => x.decision_id,
                        principalTable: "decisions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "decision_review_committee_members",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    decision_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_decision_review_committee_members", x => x.id);
                    table.ForeignKey(
                        name: "fk_decision_review_committee_members_decisions_decision_id",
                        column: x => x.decision_id,
                        principalTable: "decisions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "decision_stakeholders",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    decision_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_decision_stakeholders", x => x.id);
                    table.ForeignKey(
                        name: "fk_decision_stakeholders_decisions_decision_id",
                        column: x => x.decision_id,
                        principalTable: "decisions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "decision_state_transitions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    decision_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    from_status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    to_status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    actor_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_decision_state_transitions", x => x.id);
                    table.ForeignKey(
                        name: "fk_decision_state_transitions_decisions_decision_id",
                        column: x => x.decision_id,
                        principalTable: "decisions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_pending_decisions_tenant_id_decision_id",
                table: "pending_decisions",
                columns: new[] { "tenant_id", "decision_id" });

            migrationBuilder.CreateIndex(
                name: "ix_pending_action_items_tenant_id_decision_id",
                table: "pending_action_items",
                columns: new[] { "tenant_id", "decision_id" });

            migrationBuilder.CreateIndex(
                name: "ix_decision_approval_records_decision_id",
                table: "decision_approval_records",
                column: "decision_id");

            migrationBuilder.CreateIndex(
                name: "ix_decision_approval_records_tenant_id_approver_user_id",
                table: "decision_approval_records",
                columns: new[] { "tenant_id", "approver_user_id" });

            migrationBuilder.CreateIndex(
                name: "ix_decision_approval_records_tenant_id_decision_id_occurred_at",
                table: "decision_approval_records",
                columns: new[] { "tenant_id", "decision_id", "occurred_at" });

            migrationBuilder.CreateIndex(
                name: "ix_decision_approval_steps_decision_id_level_parallel_group_ap",
                table: "decision_approval_steps",
                columns: new[] { "decision_id", "level", "parallel_group", "approver_user_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_decision_audit_events_decision_id",
                table: "decision_audit_events",
                column: "decision_id");

            migrationBuilder.CreateIndex(
                name: "ix_decision_audit_events_tenant_id_decision_id_occurred_at",
                table: "decision_audit_events",
                columns: new[] { "tenant_id", "decision_id", "occurred_at" });

            migrationBuilder.CreateIndex(
                name: "ix_decision_categories_tenant_id",
                table: "decision_categories",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_decision_categories_tenant_id_code",
                table: "decision_categories",
                columns: new[] { "tenant_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_decision_document_links_decision_id_meeting_document_id",
                table: "decision_document_links",
                columns: new[] { "decision_id", "meeting_document_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_decision_linked_objects_decision_id_object_type_object_id",
                table: "decision_linked_objects",
                columns: new[] { "decision_id", "object_type", "object_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_decision_review_committee_members_decision_id_user_id",
                table: "decision_review_committee_members",
                columns: new[] { "decision_id", "user_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_decision_stakeholders_decision_id_user_id",
                table: "decision_stakeholders",
                columns: new[] { "decision_id", "user_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_decision_state_transitions_decision_id",
                table: "decision_state_transitions",
                column: "decision_id");

            migrationBuilder.CreateIndex(
                name: "ix_decision_state_transitions_tenant_id_decision_id_occurred_at",
                table: "decision_state_transitions",
                columns: new[] { "tenant_id", "decision_id", "occurred_at" });

            migrationBuilder.CreateIndex(
                name: "ix_decision_types_tenant_id",
                table: "decision_types",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_decision_types_tenant_id_code",
                table: "decision_types",
                columns: new[] { "tenant_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_decisions_tenant_id",
                table: "decisions",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_decisions_tenant_id_owner_user_id",
                table: "decisions",
                columns: new[] { "tenant_id", "owner_user_id" });

            migrationBuilder.CreateIndex(
                name: "ix_decisions_tenant_id_related_meeting_id",
                table: "decisions",
                columns: new[] { "tenant_id", "related_meeting_id" });

            migrationBuilder.CreateIndex(
                name: "ix_decisions_tenant_id_responsible_department_id",
                table: "decisions",
                columns: new[] { "tenant_id", "responsible_department_id" });

            migrationBuilder.CreateIndex(
                name: "ix_decisions_tenant_id_review_date",
                table: "decisions",
                columns: new[] { "tenant_id", "review_date" });

            migrationBuilder.CreateIndex(
                name: "ix_decisions_tenant_id_status",
                table: "decisions",
                columns: new[] { "tenant_id", "status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "decision_approval_records");

            migrationBuilder.DropTable(
                name: "decision_approval_steps");

            migrationBuilder.DropTable(
                name: "decision_audit_events");

            migrationBuilder.DropTable(
                name: "decision_categories");

            migrationBuilder.DropTable(
                name: "decision_document_links");

            migrationBuilder.DropTable(
                name: "decision_linked_objects");

            migrationBuilder.DropTable(
                name: "decision_review_committee_members");

            migrationBuilder.DropTable(
                name: "decision_stakeholders");

            migrationBuilder.DropTable(
                name: "decision_state_transitions");

            migrationBuilder.DropTable(
                name: "decision_types");

            migrationBuilder.DropTable(
                name: "decisions");

            migrationBuilder.DropIndex(
                name: "ix_pending_decisions_tenant_id_decision_id",
                table: "pending_decisions");

            migrationBuilder.DropIndex(
                name: "ix_pending_action_items_tenant_id_decision_id",
                table: "pending_action_items");

            migrationBuilder.DropColumn(
                name: "decision_id",
                table: "pending_decisions");

            migrationBuilder.DropColumn(
                name: "decision_id",
                table: "pending_action_items");
        }
    }
}

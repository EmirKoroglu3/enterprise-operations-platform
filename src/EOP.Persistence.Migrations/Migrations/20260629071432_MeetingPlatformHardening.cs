using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EOP.Persistence.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class MeetingPlatformHardening : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_meetings_tenant_id_start_at",
                table: "meetings");

            migrationBuilder.DropIndex(
                name: "ix_meeting_participants_meeting_id",
                table: "meeting_participants");

            migrationBuilder.DropIndex(
                name: "ix_meeting_labels_tenant_id_name",
                table: "meeting_labels");

            migrationBuilder.CreateIndex(
                name: "ix_meetings_tenant_id_meeting_room_id_start_at",
                table: "meetings",
                columns: new[] { "tenant_id", "meeting_room_id", "start_at" });

            migrationBuilder.CreateIndex(
                name: "ix_meetings_tenant_id_status_start_at",
                table: "meetings",
                columns: new[] { "tenant_id", "status", "start_at" });

            migrationBuilder.CreateIndex(
                name: "ix_meeting_participants_meeting_id_source_authorization_role_id",
                table: "meeting_participants",
                columns: new[] { "meeting_id", "source", "authorization_role_id" });

            migrationBuilder.CreateIndex(
                name: "ix_meeting_participants_meeting_id_source_department_id",
                table: "meeting_participants",
                columns: new[] { "meeting_id", "source", "department_id" });

            migrationBuilder.CreateIndex(
                name: "ix_meeting_participants_meeting_id_source_user_id",
                table: "meeting_participants",
                columns: new[] { "meeting_id", "source", "user_id" });

            migrationBuilder.CreateIndex(
                name: "ix_meeting_labels_tenant_id_name",
                table: "meeting_labels",
                columns: new[] { "tenant_id", "name" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_meetings_tenant_id_meeting_room_id_start_at",
                table: "meetings");

            migrationBuilder.DropIndex(
                name: "ix_meetings_tenant_id_status_start_at",
                table: "meetings");

            migrationBuilder.DropIndex(
                name: "ix_meeting_participants_meeting_id_source_authorization_role_id",
                table: "meeting_participants");

            migrationBuilder.DropIndex(
                name: "ix_meeting_participants_meeting_id_source_department_id",
                table: "meeting_participants");

            migrationBuilder.DropIndex(
                name: "ix_meeting_participants_meeting_id_source_user_id",
                table: "meeting_participants");

            migrationBuilder.DropIndex(
                name: "ix_meeting_labels_tenant_id_name",
                table: "meeting_labels");

            migrationBuilder.CreateIndex(
                name: "ix_meetings_tenant_id_start_at",
                table: "meetings",
                columns: new[] { "tenant_id", "start_at" });

            migrationBuilder.CreateIndex(
                name: "ix_meeting_participants_meeting_id",
                table: "meeting_participants",
                column: "meeting_id");

            migrationBuilder.CreateIndex(
                name: "ix_meeting_labels_tenant_id_name",
                table: "meeting_labels",
                columns: new[] { "tenant_id", "name" });
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddRoleColumnToRoomParticipantAndSessionParticipant : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<short>(
                name: "WillParticipate",
                schema: "app",
                table: "SessionParticipants",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0,
                oldClrType: typeof(short),
                oldType: "smallint",
                oldNullable: true,
                oldDefaultValue: (short)3);

            migrationBuilder.AddColumn<short>(
                name: "Role",
                schema: "app",
                table: "SessionParticipants",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);

            migrationBuilder.AddColumn<short>(
                name: "Role",
                schema: "app",
                table: "RoomParticipants",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Role",
                schema: "app",
                table: "SessionParticipants");

            migrationBuilder.DropColumn(
                name: "Role",
                schema: "app",
                table: "RoomParticipants");

            migrationBuilder.AlterColumn<short>(
                name: "WillParticipate",
                schema: "app",
                table: "SessionParticipants",
                type: "smallint",
                nullable: true,
                defaultValue: (short)3,
                oldClrType: typeof(short),
                oldType: "smallint");
        }
    }
}

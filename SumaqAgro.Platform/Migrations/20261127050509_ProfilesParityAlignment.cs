using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SumaqAgro.Platform.Migrations
{
    /// <inheritdoc />
    public partial class ProfilesParityAlignment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.AddColumn<string>(
                name: "dni",
                table: "profiles",
                type: "varchar(8)",
                maxLength: 8,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "headquarters_address",
                table: "cooperatives",
                type: "varchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "institutional_email",
                table: "cooperatives",
                type: "varchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "legal_representative",
                table: "cooperatives",
                type: "varchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "switchboard_phone",
                table: "cooperatives",
                type: "varchar(15)",
                maxLength: 15,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "active",
                table: "cooperative_members",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<long>(
                name: "agronomist_user_id",
                table: "agronomist_invitations",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "invitation_token",
                table: "agronomist_invitations",
                type: "varchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<long>(
                name: "producer_user_id",
                table: "agronomist_assignments",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            // Backfill existing rows before enforcing unique invitation tokens.
            migrationBuilder.Sql("UPDATE agronomist_invitations SET invitation_token = UUID() WHERE invitation_token = '';");
            migrationBuilder.Sql("UPDATE agronomist_assignments a JOIN field_plots p ON p.id = a.plot_id SET a.producer_user_id = p.owner_user_id;");
            migrationBuilder.Sql("UPDATE agronomist_invitations i JOIN users u ON LOWER(u.email) = LOWER(i.email) SET i.agronomist_user_id = u.id WHERE i.status = 'ACCEPTED';");

            migrationBuilder.CreateIndex(
                name: "i_x_agronomist_invitations_invitation_token",
                table: "agronomist_invitations",
                column: "invitation_token",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.DropIndex(
                name: "i_x_agronomist_invitations_invitation_token",
                table: "agronomist_invitations");

            migrationBuilder.DropColumn(
                name: "dni",
                table: "profiles");

            migrationBuilder.DropColumn(
                name: "headquarters_address",
                table: "cooperatives");

            migrationBuilder.DropColumn(
                name: "institutional_email",
                table: "cooperatives");

            migrationBuilder.DropColumn(
                name: "legal_representative",
                table: "cooperatives");

            migrationBuilder.DropColumn(
                name: "switchboard_phone",
                table: "cooperatives");

            migrationBuilder.DropColumn(
                name: "active",
                table: "cooperative_members");

            migrationBuilder.DropColumn(
                name: "agronomist_user_id",
                table: "agronomist_invitations");

            migrationBuilder.DropColumn(
                name: "invitation_token",
                table: "agronomist_invitations");

            migrationBuilder.DropColumn(
                name: "producer_user_id",
                table: "agronomist_assignments");

        }
    }
}

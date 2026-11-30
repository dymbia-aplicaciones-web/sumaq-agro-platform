using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SumaqAgro.Platform.Migrations
{
    /// <inheritdoc />
    public partial class ProfilesAlignment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "created_at",
                table: "profiles",
                type: "datetime",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "updated_at",
                table: "profiles",
                type: "datetime",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "created_at",
                table: "cooperatives",
                type: "datetime",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "updated_at",
                table: "cooperatives",
                type: "datetime",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "created_at",
                table: "agronomist_assignments",
                type: "datetime",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "updated_at",
                table: "agronomist_assignments",
                type: "datetime",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "created_at",
                table: "profiles");

            migrationBuilder.DropColumn(
                name: "updated_at",
                table: "profiles");

            migrationBuilder.DropColumn(
                name: "created_at",
                table: "cooperatives");

            migrationBuilder.DropColumn(
                name: "updated_at",
                table: "cooperatives");

            migrationBuilder.DropColumn(
                name: "created_at",
                table: "agronomist_assignments");

            migrationBuilder.DropColumn(
                name: "updated_at",
                table: "agronomist_assignments");
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace SumaqAgro.Platform.Migrations
{
    /// <inheritdoc />
    public partial class IamAlignment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "f_k_password_reset_tokens_users_user_id",
                table: "password_reset_tokens");

            migrationBuilder.DropForeignKey(
                name: "f_k_payments_users_user_id",
                table: "payments");

            migrationBuilder.DropForeignKey(
                name: "f_k_profiles_users_user_id",
                table: "profiles");

            migrationBuilder.DropForeignKey(
                name: "f_k_subscriptions_users_user_id",
                table: "subscriptions");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "created_at",
                table: "users",
                type: "datetime",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "updated_at",
                table: "users",
                type: "datetime",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    name = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_roles", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "user_roles",
                columns: table => new
                {
                    roles_id = table.Column<long>(type: "bigint", nullable: false),
                    users_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_user_roles", x => new { x.roles_id, x.users_id });
                    table.ForeignKey(
                        name: "f_k_user_roles_roles_roles_id",
                        column: x => x.roles_id,
                        principalTable: "roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "f_k_user_roles_users_users_id",
                        column: x => x.users_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "i_x_roles_name",
                table: "roles",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "i_x_user_roles_users_id",
                table: "user_roles",
                column: "users_id");

            migrationBuilder.AddForeignKey(
                name: "f_k_password_reset_tokens__user_user_id",
                table: "password_reset_tokens",
                column: "user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            // Seed the role catalog and move the single role of each account into the join table
            // before the legacy column is dropped, so no existing assignment is lost.
            migrationBuilder.Sql(
                "INSERT INTO roles (name) VALUES ('Farmer'), ('CooperativeDirector'), ('Agronomist');");

            migrationBuilder.Sql(
                """
                INSERT INTO user_roles (roles_id, users_id)
                SELECT r.id, u.id
                FROM users u
                JOIN roles r ON r.name = CASE u.role
                    WHEN 'ROLE_FARMER' THEN 'Farmer'
                    WHEN 'ROLE_COOPERATIVE_DIRECTOR' THEN 'CooperativeDirector'
                    WHEN 'ROLE_AGRONOMIST' THEN 'Agronomist'
                END
                WHERE u.role IN ('ROLE_FARMER', 'ROLE_COOPERATIVE_DIRECTOR', 'ROLE_AGRONOMIST');
                """);

            migrationBuilder.DropColumn(
                name: "role",
                table: "users");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "f_k_password_reset_tokens__user_user_id",
                table: "password_reset_tokens");

            migrationBuilder.AddColumn<string>(
                name: "role",
                table: "users",
                type: "varchar(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            // Restore the single role of each account from the join table before it is dropped
            migrationBuilder.Sql(
                """
                UPDATE users u
                JOIN user_roles ur ON ur.users_id = u.id
                JOIN roles r ON r.id = ur.roles_id
                SET u.role = CASE r.name
                    WHEN 'Farmer' THEN 'ROLE_FARMER'
                    WHEN 'CooperativeDirector' THEN 'ROLE_COOPERATIVE_DIRECTOR'
                    WHEN 'Agronomist' THEN 'ROLE_AGRONOMIST'
                END;
                """);

            migrationBuilder.DropTable(
                name: "user_roles");

            migrationBuilder.DropTable(
                name: "roles");

            migrationBuilder.DropColumn(
                name: "created_at",
                table: "users");

            migrationBuilder.DropColumn(
                name: "updated_at",
                table: "users");

            migrationBuilder.AddForeignKey(
                name: "f_k_password_reset_tokens_users_user_id",
                table: "password_reset_tokens",
                column: "user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "f_k_payments_users_user_id",
                table: "payments",
                column: "user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "f_k_profiles_users_user_id",
                table: "profiles",
                column: "user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "f_k_subscriptions_users_user_id",
                table: "subscriptions",
                column: "user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}

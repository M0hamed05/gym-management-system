using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using GymManagementSystem.Infrastructure.Persistence;

#nullable disable

namespace GymManagementSystem.Infrastructure.Persistence.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261204090000_LinkEmployeesToIdentityUsers")]
public partial class LinkEmployeesToIdentityUsers : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "IdentityUserId",
            table: "Employees",
            type: "nvarchar(450)",
            maxLength: 450,
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Employees_IdentityUserId",
            table: "Employees",
            column: "IdentityUserId",
            unique: true,
            filter: "[IdentityUserId] IS NOT NULL");

        migrationBuilder.AddForeignKey(
            name: "FK_Employees_AspNetUsers_IdentityUserId",
            table: "Employees",
            column: "IdentityUserId",
            principalTable: "AspNetUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.Sql("""
            WITH TrainerAccountCandidates AS
            (
                SELECT
                    t.Id AS TrainerId,
                    u.Id AS UserId,
                    ROW_NUMBER() OVER (
                        PARTITION BY u.Id
                        ORDER BY t.CreatedAt, t.Id
                    ) AS MatchNumber
                FROM Trainers t
                INNER JOIN AspNetUsers u
                    ON LOWER(u.Email) = LOWER(t.Email)
                WHERE t.IdentityUserId IS NULL
                  AND t.Email IS NOT NULL
                  AND NOT EXISTS (
                      SELECT 1 FROM Trainers existing
                      WHERE existing.IdentityUserId = u.Id
                  )
            )
            UPDATE t
            SET t.IdentityUserId = candidates.UserId
            FROM Trainers t
            INNER JOIN TrainerAccountCandidates candidates
                ON candidates.TrainerId = t.Id
            WHERE candidates.MatchNumber = 1;

            UPDATE e
            SET e.IdentityUserId = t.IdentityUserId
            FROM Employees e
            INNER JOIN Trainers t ON t.EmployeeId = e.Id
            WHERE t.IdentityUserId IS NOT NULL;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Employees_AspNetUsers_IdentityUserId",
            table: "Employees");
        migrationBuilder.DropIndex(
            name: "IX_Employees_IdentityUserId",
            table: "Employees");
        migrationBuilder.DropColumn(
            name: "IdentityUserId",
            table: "Employees");
    }
}

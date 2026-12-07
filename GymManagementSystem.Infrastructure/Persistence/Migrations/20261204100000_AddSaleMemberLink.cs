using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Infrastructure;
using GymManagementSystem.Infrastructure.Persistence;

#nullable disable
namespace GymManagementSystem.Infrastructure.Persistence.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261204100000_AddSaleMemberLink")]
public partial class AddSaleMemberLink : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(name: "MemberId", table: "Sales", type: "uniqueidentifier", nullable: true);
        migrationBuilder.CreateIndex(name: "IX_Sales_MemberId", table: "Sales", column: "MemberId");
        migrationBuilder.AddForeignKey(name: "FK_Sales_Members_MemberId", table: "Sales", column: "MemberId", principalTable: "Members", principalColumn: "Id", onDelete: ReferentialAction.SetNull);
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(name: "FK_Sales_Members_MemberId", table: "Sales");
        migrationBuilder.DropIndex(name: "IX_Sales_MemberId", table: "Sales");
        migrationBuilder.DropColumn(name: "MemberId", table: "Sales");
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymManagementSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSubscriptionFreezeAndApproval : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "ApprovedDiscountAmount",
                table: "MemberSubscriptions",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "DiscountApprovedAt",
                table: "MemberSubscriptions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DiscountApprovedBy",
                table: "MemberSubscriptions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FreezeCount",
                table: "MemberSubscriptions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "FreezeEndDate",
                table: "MemberSubscriptions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FreezeStartDate",
                table: "MemberSubscriptions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastFrozenAt",
                table: "MemberSubscriptions",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApprovedDiscountAmount",
                table: "MemberSubscriptions");

            migrationBuilder.DropColumn(
                name: "DiscountApprovedAt",
                table: "MemberSubscriptions");

            migrationBuilder.DropColumn(
                name: "DiscountApprovedBy",
                table: "MemberSubscriptions");

            migrationBuilder.DropColumn(
                name: "FreezeCount",
                table: "MemberSubscriptions");

            migrationBuilder.DropColumn(
                name: "FreezeEndDate",
                table: "MemberSubscriptions");

            migrationBuilder.DropColumn(
                name: "FreezeStartDate",
                table: "MemberSubscriptions");

            migrationBuilder.DropColumn(
                name: "LastFrozenAt",
                table: "MemberSubscriptions");
        }
    }
}

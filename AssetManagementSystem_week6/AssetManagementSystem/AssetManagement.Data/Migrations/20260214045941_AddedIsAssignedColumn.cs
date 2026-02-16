using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AssetManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddedIsAssignedColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsAssigned",
                table: "Assets",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "AssetTypes",
                keyColumn: "AssetTypeId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 14, 4, 59, 38, 692, DateTimeKind.Utc).AddTicks(512));

            migrationBuilder.UpdateData(
                table: "AssetTypes",
                keyColumn: "AssetTypeId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 14, 4, 59, 38, 692, DateTimeKind.Utc).AddTicks(513));

            migrationBuilder.UpdateData(
                table: "AssetTypes",
                keyColumn: "AssetTypeId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 14, 4, 59, 38, 692, DateTimeKind.Utc).AddTicks(514));

            migrationBuilder.UpdateData(
                table: "RequestStatuses",
                keyColumn: "RequestStatusId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 14, 4, 59, 38, 692, DateTimeKind.Utc).AddTicks(485));

            migrationBuilder.UpdateData(
                table: "RequestStatuses",
                keyColumn: "RequestStatusId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 14, 4, 59, 38, 692, DateTimeKind.Utc).AddTicks(487));

            migrationBuilder.UpdateData(
                table: "RequestStatuses",
                keyColumn: "RequestStatusId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 14, 4, 59, 38, 692, DateTimeKind.Utc).AddTicks(488));

            migrationBuilder.UpdateData(
                table: "RequestStatuses",
                keyColumn: "RequestStatusId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 14, 4, 59, 38, 692, DateTimeKind.Utc).AddTicks(488));

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumn: "UserRoleId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 14, 4, 59, 38, 692, DateTimeKind.Utc).AddTicks(338));

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumn: "UserRoleId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 14, 4, 59, 38, 692, DateTimeKind.Utc).AddTicks(341));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsAssigned",
                table: "Assets");

            migrationBuilder.UpdateData(
                table: "AssetTypes",
                keyColumn: "AssetTypeId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 13, 11, 12, 19, 828, DateTimeKind.Utc).AddTicks(5410));

            migrationBuilder.UpdateData(
                table: "AssetTypes",
                keyColumn: "AssetTypeId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 13, 11, 12, 19, 828, DateTimeKind.Utc).AddTicks(5412));

            migrationBuilder.UpdateData(
                table: "AssetTypes",
                keyColumn: "AssetTypeId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 13, 11, 12, 19, 828, DateTimeKind.Utc).AddTicks(5413));

            migrationBuilder.UpdateData(
                table: "RequestStatuses",
                keyColumn: "RequestStatusId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 13, 11, 12, 19, 828, DateTimeKind.Utc).AddTicks(5368));

            migrationBuilder.UpdateData(
                table: "RequestStatuses",
                keyColumn: "RequestStatusId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 13, 11, 12, 19, 828, DateTimeKind.Utc).AddTicks(5371));

            migrationBuilder.UpdateData(
                table: "RequestStatuses",
                keyColumn: "RequestStatusId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 13, 11, 12, 19, 828, DateTimeKind.Utc).AddTicks(5372));

            migrationBuilder.UpdateData(
                table: "RequestStatuses",
                keyColumn: "RequestStatusId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 13, 11, 12, 19, 828, DateTimeKind.Utc).AddTicks(5373));

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumn: "UserRoleId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 13, 11, 12, 19, 828, DateTimeKind.Utc).AddTicks(5126));

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumn: "UserRoleId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 13, 11, 12, 19, 828, DateTimeKind.Utc).AddTicks(5131));
        }
    }
}

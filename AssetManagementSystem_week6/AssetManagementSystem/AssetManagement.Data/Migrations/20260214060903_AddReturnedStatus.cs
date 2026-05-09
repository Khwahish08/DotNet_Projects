using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AssetManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddReturnedStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AssetTypes",
                keyColumn: "AssetTypeId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 14, 6, 9, 0, 431, DateTimeKind.Utc).AddTicks(6796));

            migrationBuilder.UpdateData(
                table: "AssetTypes",
                keyColumn: "AssetTypeId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 14, 6, 9, 0, 431, DateTimeKind.Utc).AddTicks(6799));

            migrationBuilder.UpdateData(
                table: "AssetTypes",
                keyColumn: "AssetTypeId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 14, 6, 9, 0, 431, DateTimeKind.Utc).AddTicks(6801));

            migrationBuilder.UpdateData(
                table: "RequestStatuses",
                keyColumn: "RequestStatusId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 14, 6, 9, 0, 431, DateTimeKind.Utc).AddTicks(6708));

            migrationBuilder.UpdateData(
                table: "RequestStatuses",
                keyColumn: "RequestStatusId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 14, 6, 9, 0, 431, DateTimeKind.Utc).AddTicks(6712));

            migrationBuilder.UpdateData(
                table: "RequestStatuses",
                keyColumn: "RequestStatusId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 14, 6, 9, 0, 431, DateTimeKind.Utc).AddTicks(6714));

            migrationBuilder.UpdateData(
                table: "RequestStatuses",
                keyColumn: "RequestStatusId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 14, 6, 9, 0, 431, DateTimeKind.Utc).AddTicks(6716));

            migrationBuilder.InsertData(
                table: "RequestStatuses",
                columns: new[] { "RequestStatusId", "CreatedBy", "CreatedDate", "IsDeleted", "RequestStatusName", "UpdatedBy", "UpdatedDate" },
                values: new object[] { 5, null, new DateTime(2026, 2, 14, 6, 9, 0, 431, DateTimeKind.Utc).AddTicks(6718), false, "Returned", null, null });

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumn: "UserRoleId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 14, 6, 9, 0, 431, DateTimeKind.Utc).AddTicks(6349));

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumn: "UserRoleId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 14, 6, 9, 0, 431, DateTimeKind.Utc).AddTicks(6354));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestStatuses",
                keyColumn: "RequestStatusId",
                keyValue: 5);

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
    }
}

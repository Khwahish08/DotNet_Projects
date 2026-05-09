using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AssetManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class ChangedDateOnlyToDateTime : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "ExpiryDate",
                table: "SoftwareLicenses",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AlterColumn<DateTime>(
                name: "PublishDate",
                table: "Books",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ReturnDate",
                table: "AssetRequests",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "IssueDate",
                table: "AssetRequests",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "AssetTypes",
                keyColumn: "AssetTypeId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 15, 11, 25, 35, 543, DateTimeKind.Utc).AddTicks(2029));

            migrationBuilder.UpdateData(
                table: "AssetTypes",
                keyColumn: "AssetTypeId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 15, 11, 25, 35, 543, DateTimeKind.Utc).AddTicks(2033));

            migrationBuilder.UpdateData(
                table: "AssetTypes",
                keyColumn: "AssetTypeId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 15, 11, 25, 35, 543, DateTimeKind.Utc).AddTicks(2036));

            migrationBuilder.UpdateData(
                table: "RequestStatuses",
                keyColumn: "RequestStatusId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 15, 11, 25, 35, 543, DateTimeKind.Utc).AddTicks(1947));

            migrationBuilder.UpdateData(
                table: "RequestStatuses",
                keyColumn: "RequestStatusId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 15, 11, 25, 35, 543, DateTimeKind.Utc).AddTicks(1950));

            migrationBuilder.UpdateData(
                table: "RequestStatuses",
                keyColumn: "RequestStatusId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 15, 11, 25, 35, 543, DateTimeKind.Utc).AddTicks(1953));

            migrationBuilder.UpdateData(
                table: "RequestStatuses",
                keyColumn: "RequestStatusId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 15, 11, 25, 35, 543, DateTimeKind.Utc).AddTicks(1955));

            migrationBuilder.UpdateData(
                table: "RequestStatuses",
                keyColumn: "RequestStatusId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 15, 11, 25, 35, 543, DateTimeKind.Utc).AddTicks(1957));

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumn: "UserRoleId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 15, 11, 25, 35, 543, DateTimeKind.Utc).AddTicks(1578));

            migrationBuilder.UpdateData(
                table: "UserRoles",
                keyColumn: "UserRoleId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 15, 11, 25, 35, 543, DateTimeKind.Utc).AddTicks(1585));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateOnly>(
                name: "ExpiryDate",
                table: "SoftwareLicenses",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "PublishDate",
                table: "Books",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "ReturnDate",
                table: "AssetRequests",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "IssueDate",
                table: "AssetRequests",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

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

            migrationBuilder.UpdateData(
                table: "RequestStatuses",
                keyColumn: "RequestStatusId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 14, 6, 9, 0, 431, DateTimeKind.Utc).AddTicks(6718));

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
    }
}

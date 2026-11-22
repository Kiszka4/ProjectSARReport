using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjectSARReport.Migrations
{
    /// <inheritdoc />
    public partial class ExpandSARAndRiskModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "TransactionHash",
                table: "TransactionAnomalies",
                type: "nvarchar(66)",
                maxLength: 66,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "ToAddress",
                table: "TransactionAnomalies",
                type: "nvarchar(42)",
                maxLength: 42,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "FromAddress",
                table: "TransactionAnomalies",
                type: "nvarchar(42)",
                maxLength: 42,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "AnomalyType",
                table: "TransactionAnomalies",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Amount",
                table: "TransactionAnomalies",
                type: "decimal(38,18)",
                precision: 38,
                scale: 18,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,8)",
                oldPrecision: 18,
                oldScale: 8);

            migrationBuilder.AddColumn<decimal>(
                name: "AmountUsd",
                table: "TransactionAnomalies",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsSuspicious",
                table: "TransactionAnomalies",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "ReportNumber",
                table: "SARReports",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<decimal>(
                name: "Amount",
                table: "SARReports",
                type: "decimal(38,18)",
                precision: 38,
                scale: 18,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "AmountUsd",
                table: "SARReports",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FromAddress",
                table: "SARReports",
                type: "nvarchar(42)",
                maxLength: 42,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "RiskScore",
                table: "SARReports",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "SARReports",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Summary",
                table: "SARReports",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SuspicionReason",
                table: "SARReports",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ToAddress",
                table: "SARReports",
                type: "nvarchar(42)",
                maxLength: 42,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TransactionHash",
                table: "SARReports",
                type: "nvarchar(66)",
                maxLength: 66,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "RiskFindings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransactionAnomalyId = table.Column<int>(type: "int", nullable: false),
                    RuleCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    RiskPoints = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskFindings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RiskFindings_TransactionAnomalies_TransactionAnomalyId",
                        column: x => x.TransactionAnomalyId,
                        principalTable: "TransactionAnomalies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WatchlistedAddresses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address = table.Column<string>(type: "nvarchar(42)", maxLength: 42, nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    AddedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WatchlistedAddresses", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SARReports_ReportNumber",
                table: "SARReports",
                column: "ReportNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SARReports_TransactionAnomalyId",
                table: "SARReports",
                column: "TransactionAnomalyId");

            migrationBuilder.CreateIndex(
                name: "IX_RiskFindings_TransactionAnomalyId",
                table: "RiskFindings",
                column: "TransactionAnomalyId");

            migrationBuilder.CreateIndex(
                name: "IX_WatchlistedAddresses_Address",
                table: "WatchlistedAddresses",
                column: "Address",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_SARReports_TransactionAnomalies_TransactionAnomalyId",
                table: "SARReports",
                column: "TransactionAnomalyId",
                principalTable: "TransactionAnomalies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SARReports_TransactionAnomalies_TransactionAnomalyId",
                table: "SARReports");

            migrationBuilder.DropTable(
                name: "RiskFindings");

            migrationBuilder.DropTable(
                name: "WatchlistedAddresses");

            migrationBuilder.DropIndex(
                name: "IX_SARReports_ReportNumber",
                table: "SARReports");

            migrationBuilder.DropIndex(
                name: "IX_SARReports_TransactionAnomalyId",
                table: "SARReports");

            migrationBuilder.DropColumn(
                name: "AmountUsd",
                table: "TransactionAnomalies");

            migrationBuilder.DropColumn(
                name: "IsSuspicious",
                table: "TransactionAnomalies");

            migrationBuilder.DropColumn(
                name: "Amount",
                table: "SARReports");

            migrationBuilder.DropColumn(
                name: "AmountUsd",
                table: "SARReports");

            migrationBuilder.DropColumn(
                name: "FromAddress",
                table: "SARReports");

            migrationBuilder.DropColumn(
                name: "RiskScore",
                table: "SARReports");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "SARReports");

            migrationBuilder.DropColumn(
                name: "Summary",
                table: "SARReports");

            migrationBuilder.DropColumn(
                name: "SuspicionReason",
                table: "SARReports");

            migrationBuilder.DropColumn(
                name: "ToAddress",
                table: "SARReports");

            migrationBuilder.DropColumn(
                name: "TransactionHash",
                table: "SARReports");

            migrationBuilder.AlterColumn<string>(
                name: "TransactionHash",
                table: "TransactionAnomalies",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(66)",
                oldMaxLength: 66);

            migrationBuilder.AlterColumn<string>(
                name: "ToAddress",
                table: "TransactionAnomalies",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(42)",
                oldMaxLength: 42);

            migrationBuilder.AlterColumn<string>(
                name: "FromAddress",
                table: "TransactionAnomalies",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(42)",
                oldMaxLength: 42);

            migrationBuilder.AlterColumn<string>(
                name: "AnomalyType",
                table: "TransactionAnomalies",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Amount",
                table: "TransactionAnomalies",
                type: "decimal(18,8)",
                precision: 18,
                scale: 8,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(38,18)",
                oldPrecision: 38,
                oldScale: 18);

            migrationBuilder.AlterColumn<string>(
                name: "ReportNumber",
                table: "SARReports",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);
        }
    }
}

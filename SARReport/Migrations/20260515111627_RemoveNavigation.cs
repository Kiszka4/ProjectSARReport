using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjectSARReport.Migrations
{
    /// <inheritdoc />
    public partial class RemoveNavigation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SARReports_TransactionAnomalies_TransactionAnomalyId",
                table: "SARReports");

            migrationBuilder.DropIndex(
                name: "IX_SARReports_TransactionAnomalyId",
                table: "SARReports");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_SARReports_TransactionAnomalyId",
                table: "SARReports",
                column: "TransactionAnomalyId");

            migrationBuilder.AddForeignKey(
                name: "FK_SARReports_TransactionAnomalies_TransactionAnomalyId",
                table: "SARReports",
                column: "TransactionAnomalyId",
                principalTable: "TransactionAnomalies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}

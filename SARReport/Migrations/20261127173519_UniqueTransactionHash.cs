using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjectSARReport.Migrations
{
    /// <inheritdoc />
    public partial class UniqueTransactionHash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_TransactionAnomalies_TransactionHash",
                table: "TransactionAnomalies",
                column: "TransactionHash",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TransactionAnomalies_TransactionHash",
                table: "TransactionAnomalies");
        }
    }
}

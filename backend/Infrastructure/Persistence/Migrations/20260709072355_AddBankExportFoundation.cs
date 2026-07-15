using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SMIT.HR.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddBankExportFoundation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BankExportBatches",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayrollRunId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WpsFileId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PayrollPeriodId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayrollPeriodCode = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: false),
                    PayrollPeriodName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    PayrollPeriodStartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    PayrollPeriodEndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    PayrollGroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PayrollGroupCode = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: true),
                    PayrollGroupNameEnglish = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    PayrollGroupNameArabic = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    BatchNumber = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    BankName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    BankCode = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: true),
                    ExportFileName = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    ExportFormat = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    GeneratedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GeneratedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TotalEmployees = table.Column<int>(type: "int", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BankExportBatches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BankExportBatches_PayrollRuns_PayrollRunId",
                        column: x => x.PayrollRunId,
                        principalTable: "PayrollRuns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BankExportBatches_WpsFiles_WpsFileId",
                        column: x => x.WpsFileId,
                        principalTable: "WpsFiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BankExportLines",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BankExportBatchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeNumber = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    EmployeeNameEnglish = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EmployeeNameArabic = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    BankName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Iban = table.Column<string>(type: "varchar(24)", unicode: false, maxLength: 24, nullable: false),
                    NetSalary = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PayrollPeriodStartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    PayrollPeriodEndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    PaymentReference = table.Column<string>(type: "varchar(80)", unicode: false, maxLength: 80, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ValidationErrors = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BankExportLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BankExportLines_BankExportBatches_BankExportBatchId",
                        column: x => x.BankExportBatchId,
                        principalTable: "BankExportBatches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BankExportBatches_BatchNumber",
                table: "BankExportBatches",
                column: "BatchNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BankExportBatches_PayrollRunId",
                table: "BankExportBatches",
                column: "PayrollRunId",
                unique: true,
                filter: "[IsActive] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_BankExportBatches_Status",
                table: "BankExportBatches",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_BankExportBatches_WpsFileId",
                table: "BankExportBatches",
                column: "WpsFileId");

            migrationBuilder.CreateIndex(
                name: "IX_BankExportLines_BankExportBatchId",
                table: "BankExportLines",
                column: "BankExportBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_BankExportLines_EmployeeId",
                table: "BankExportLines",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_BankExportLines_PaymentReference",
                table: "BankExportLines",
                column: "PaymentReference",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BankExportLines");

            migrationBuilder.DropTable(
                name: "BankExportBatches");
        }
    }
}

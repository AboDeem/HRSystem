using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SMIT.HR.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddWpsFileFoundation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "WpsFiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayrollRunId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                    table.PrimaryKey("PK_WpsFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WpsFiles_PayrollRuns_PayrollRunId",
                        column: x => x.PayrollRunId,
                        principalTable: "PayrollRuns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WpsFileLines",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WpsFileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeNumber = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    EmployeeNameEnglish = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EmployeeNameArabic = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IdentityDocumentType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    IdentityDocumentNumber = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    BankName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Iban = table.Column<string>(type: "varchar(24)", unicode: false, maxLength: 24, nullable: false),
                    NetSalary = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    BasicSalary = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    HousingAllowance = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TotalEarnings = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TotalDeductions = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PayrollPeriodStartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    PayrollPeriodEndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ValidationErrors = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WpsFileLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WpsFileLines_WpsFiles_WpsFileId",
                        column: x => x.WpsFileId,
                        principalTable: "WpsFiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WpsFileLines_EmployeeId",
                table: "WpsFileLines",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_WpsFileLines_WpsFileId",
                table: "WpsFileLines",
                column: "WpsFileId");

            migrationBuilder.CreateIndex(
                name: "IX_WpsFiles_BatchNumber",
                table: "WpsFiles",
                column: "BatchNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WpsFiles_PayrollRunId",
                table: "WpsFiles",
                column: "PayrollRunId",
                unique: true,
                filter: "[IsActive] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_WpsFiles_Status",
                table: "WpsFiles",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WpsFileLines");

            migrationBuilder.DropTable(
                name: "WpsFiles");
        }
    }
}

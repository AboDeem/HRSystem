using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SMIT.HR.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPayrollRunSnapshotEnhancements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SourceWarning",
                table: "PayrollRunEmployees",
                newName: "CalculationNotes");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeduction",
                table: "PayrollRunLines",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsEarning",
                table: "PayrollRunLines",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "CalculationStatus",
                table: "PayrollRunEmployees",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "ContractBasicSalary",
                table: "PayrollRunEmployees",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ContractHousingAllowance",
                table: "PayrollRunEmployees",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContractNumber",
                table: "PayrollRunEmployees",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ContractTransportationAllowance",
                table: "PayrollRunEmployees",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContractType",
                table: "PayrollRunEmployees",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeNameArabic",
                table: "PayrollRunEmployees",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EmployeeNameEnglish",
                table: "PayrollRunEmployees",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EmployeeNumber",
                table: "PayrollRunEmployees",
                type: "varchar(20)",
                unicode: false,
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PayrollGroupCode",
                table: "PayrollRunEmployees",
                type: "varchar(30)",
                unicode: false,
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PayrollGroupNameArabic",
                table: "PayrollRunEmployees",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PayrollGroupNameEnglish",
                table: "PayrollRunEmployees",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "PayrollPeriods",
                type: "bit",
                nullable: false,
                defaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDeduction",
                table: "PayrollRunLines");

            migrationBuilder.DropColumn(
                name: "IsEarning",
                table: "PayrollRunLines");

            migrationBuilder.DropColumn(
                name: "CalculationStatus",
                table: "PayrollRunEmployees");

            migrationBuilder.DropColumn(
                name: "ContractBasicSalary",
                table: "PayrollRunEmployees");

            migrationBuilder.DropColumn(
                name: "ContractHousingAllowance",
                table: "PayrollRunEmployees");

            migrationBuilder.DropColumn(
                name: "ContractNumber",
                table: "PayrollRunEmployees");

            migrationBuilder.DropColumn(
                name: "ContractTransportationAllowance",
                table: "PayrollRunEmployees");

            migrationBuilder.DropColumn(
                name: "ContractType",
                table: "PayrollRunEmployees");

            migrationBuilder.DropColumn(
                name: "EmployeeNameArabic",
                table: "PayrollRunEmployees");

            migrationBuilder.DropColumn(
                name: "EmployeeNameEnglish",
                table: "PayrollRunEmployees");

            migrationBuilder.DropColumn(
                name: "EmployeeNumber",
                table: "PayrollRunEmployees");

            migrationBuilder.DropColumn(
                name: "PayrollGroupCode",
                table: "PayrollRunEmployees");

            migrationBuilder.DropColumn(
                name: "PayrollGroupNameArabic",
                table: "PayrollRunEmployees");

            migrationBuilder.DropColumn(
                name: "PayrollGroupNameEnglish",
                table: "PayrollRunEmployees");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "PayrollPeriods");

            migrationBuilder.RenameColumn(
                name: "CalculationNotes",
                table: "PayrollRunEmployees",
                newName: "SourceWarning");
        }
    }
}

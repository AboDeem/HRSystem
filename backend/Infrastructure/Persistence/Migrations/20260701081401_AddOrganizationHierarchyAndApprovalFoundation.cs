using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SMIT.HR.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddOrganizationHierarchyAndApprovalFoundation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ApprovalWorkflowDefinitions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    NameEnglish = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    NameArabic = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RequiresApproval = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApprovalWorkflowDefinitions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ApprovalStepHistory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WorkflowDefinitionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequestType = table.Column<string>(type: "varchar(80)", unicode: false, maxLength: 80, nullable: false),
                    StepOrder = table.Column<int>(type: "int", nullable: false),
                    StepName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ApproverType = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    ApproverRole = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ApproverEmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ActionedByEmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ActionedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApprovalStepHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApprovalStepHistory_ApprovalWorkflowDefinitions_WorkflowDefinitionId",
                        column: x => x.WorkflowDefinitionId,
                        principalTable: "ApprovalWorkflowDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ApprovalStepHistory_Employees_ActionedByEmployeeId",
                        column: x => x.ActionedByEmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ApprovalStepHistory_Employees_ApproverEmployeeId",
                        column: x => x.ApproverEmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ApprovalWorkflowStepDefinitions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WorkflowDefinitionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StepOrder = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ApproverType = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    ApproverRole = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SpecificApproverEmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApprovalWorkflowStepDefinitions", x => x.Id);
                    table.CheckConstraint("CK_ApprovalWorkflowStepDefinitions_RoleApprover", "ApproverType <> 'Role' OR ApproverRole IS NOT NULL");
                    table.ForeignKey(
                        name: "FK_ApprovalWorkflowStepDefinitions_ApprovalWorkflowDefinitions_WorkflowDefinitionId",
                        column: x => x.WorkflowDefinitionId,
                        principalTable: "ApprovalWorkflowDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ApprovalWorkflowStepDefinitions_Employees_SpecificApproverEmployeeId",
                        column: x => x.SpecificApproverEmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Employees_ManagerEmployeeId",
                table: "Employees",
                column: "ManagerEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalStepHistory_ActionedByEmployeeId",
                table: "ApprovalStepHistory",
                column: "ActionedByEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalStepHistory_ApproverEmployeeId",
                table: "ApprovalStepHistory",
                column: "ApproverEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalStepHistory_RequestType_RequestId",
                table: "ApprovalStepHistory",
                columns: new[] { "RequestType", "RequestId" });

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalStepHistory_WorkflowDefinitionId",
                table: "ApprovalStepHistory",
                column: "WorkflowDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalWorkflowDefinitions_Code",
                table: "ApprovalWorkflowDefinitions",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalWorkflowStepDefinitions_SpecificApproverEmployeeId",
                table: "ApprovalWorkflowStepDefinitions",
                column: "SpecificApproverEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalWorkflowStepDefinitions_WorkflowDefinitionId_StepOrder",
                table: "ApprovalWorkflowStepDefinitions",
                columns: new[] { "WorkflowDefinitionId", "StepOrder" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ApprovalStepHistory");

            migrationBuilder.DropTable(
                name: "ApprovalWorkflowStepDefinitions");

            migrationBuilder.DropTable(
                name: "ApprovalWorkflowDefinitions");

            migrationBuilder.DropIndex(
                name: "IX_Employees_ManagerEmployeeId",
                table: "Employees");
        }
    }
}

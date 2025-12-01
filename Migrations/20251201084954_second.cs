using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LoanMangement.Migrations
{
    /// <inheritdoc />
    public partial class second : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BackgroundVerifications_LoanOfficers_AssignedOfficerId",
                table: "BackgroundVerifications");

            migrationBuilder.DropForeignKey(
                name: "FK_LoanApplications_Customers_CustomerId",
                table: "LoanApplications");

            migrationBuilder.DropForeignKey(
                name: "FK_LoanApplications_Users_UserId",
                table: "LoanApplications");

            migrationBuilder.DropForeignKey(
                name: "FK_LoanVerifications_LoanOfficers_AssignedOfficerId",
                table: "LoanVerifications");

            migrationBuilder.DropIndex(
                name: "IX_LoanVerifications_LoanApplicationId",
                table: "LoanVerifications");

            migrationBuilder.DropIndex(
                name: "IX_BackgroundVerifications_LoanApplicationId",
                table: "BackgroundVerifications");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "ApprovedAmount",
                table: "LoanVerifications");

            migrationBuilder.DropColumn(
                name: "VerificationCriteria",
                table: "LoanVerifications");

            migrationBuilder.DropColumn(
                name: "JoinDate",
                table: "LoanOfficers");

            migrationBuilder.DropColumn(
                name: "InterestRate",
                table: "LoanApplications");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "HelpReports");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "HelpReports");

            migrationBuilder.DropColumn(
                name: "Response",
                table: "Feedbacks");

            migrationBuilder.DropColumn(
                name: "DisplayOrder",
                table: "FeedbackQuestions");

            migrationBuilder.DropColumn(
                name: "CreditScoreCheck",
                table: "BackgroundVerifications");

            migrationBuilder.DropColumn(
                name: "CriminalRecordCheck",
                table: "BackgroundVerifications");

            migrationBuilder.DropColumn(
                name: "DocumentStatus",
                table: "BackgroundVerifications");

            migrationBuilder.RenameColumn(
                name: "IsEligible",
                table: "LoanVerifications",
                newName: "IncomeVerification");

            migrationBuilder.RenameColumn(
                name: "AssignedOfficerId",
                table: "LoanVerifications",
                newName: "VerifiedByOfficerId");

            migrationBuilder.RenameIndex(
                name: "IX_LoanVerifications_AssignedOfficerId",
                table: "LoanVerifications",
                newName: "IX_LoanVerifications_VerifiedByOfficerId");

            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "LoanOfficers",
                newName: "Specialization");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "LoanApplications",
                newName: "AssignedOfficerId");

            migrationBuilder.RenameColumn(
                name: "TenureMonths",
                table: "LoanApplications",
                newName: "DurationMonths");

            migrationBuilder.RenameColumn(
                name: "RejectionReason",
                table: "LoanApplications",
                newName: "IncomeProof");

            migrationBuilder.RenameColumn(
                name: "ApprovalDate",
                table: "LoanApplications",
                newName: "UpdatedDate");

            migrationBuilder.RenameColumn(
                name: "ApplicationDate",
                table: "LoanApplications",
                newName: "AppliedDate");

            migrationBuilder.RenameIndex(
                name: "IX_LoanApplications_UserId",
                table: "LoanApplications",
                newName: "IX_LoanApplications_AssignedOfficerId");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "HelpReports",
                newName: "ReportedDate");

            migrationBuilder.RenameColumn(
                name: "Content",
                table: "HelpReports",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "SubmittedAt",
                table: "Feedbacks",
                newName: "SubmittedDate");

            migrationBuilder.RenameColumn(
                name: "PanNumber",
                table: "Customers",
                newName: "EmploymentType");

            migrationBuilder.RenameColumn(
                name: "Occupation",
                table: "Customers",
                newName: "CompanyName");

            migrationBuilder.RenameColumn(
                name: "AssignedOfficerId",
                table: "BackgroundVerifications",
                newName: "VerifiedByOfficerId");

            migrationBuilder.RenameIndex(
                name: "IX_BackgroundVerifications_AssignedOfficerId",
                table: "BackgroundVerifications",
                newName: "IX_BackgroundVerifications_VerifiedByOfficerId");

            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "Admins",
                newName: "ContactNumber");

            migrationBuilder.RenameColumn(
                name: "AdminType",
                table: "Admins",
                newName: "AdminName");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Users",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<int>(
                name: "Role",
                table: "Users",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Users",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "LoanVerifications",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<decimal>(
                name: "ApprovedInterestRate",
                table: "LoanVerifications",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CollateralVerification",
                table: "LoanVerifications",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "LoanVerifications",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "DocumentVerification",
                table: "LoanVerifications",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "EligibilityVerification",
                table: "LoanVerifications",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "EligibleAmount",
                table: "LoanVerifications",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<string>(
                name: "EmployeeId",
                table: "LoanOfficers",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "OfficerName",
                table: "LoanOfficers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "LoanOfficers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "LoanApplications",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "LoanType",
                table: "LoanApplications",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "AddressProof",
                table: "LoanApplications",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EmploymentProof",
                table: "LoanApplications",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Remarks",
                table: "LoanApplications",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AssignedToAdminId",
                table: "HelpReports",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Priority",
                table: "HelpReports",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ReportedByUserId",
                table: "HelpReports",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResolutionNotes",
                table: "HelpReports",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "ResolvedDate",
                table: "HelpReports",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "FeedbackQuestions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "FeedbackQuestions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AadharNumber",
                table: "Customers",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<decimal>(
                name: "CurrentDebt",
                table: "Customers",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "PANCard",
                table: "Customers",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "BackgroundVerifications",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<bool>(
                name: "EmploymentVerification",
                table: "BackgroundVerifications",
                type: "bit",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<bool>(
                name: "AddressVerification",
                table: "BackgroundVerifications",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "BackgroundVerifications",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreditScore",
                table: "BackgroundVerifications",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "CreditScoreVerification",
                table: "BackgroundVerifications",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CriminalRecordVerification",
                table: "BackgroundVerifications",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.InsertData(
                table: "FeedbackQuestions",
                columns: new[] { "Id", "CreatedAt", "IsActive", "QuestionText", "QuestionType", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 12, 1, 8, 49, 53, 533, DateTimeKind.Utc).AddTicks(9258), true, "How satisfied are you with our loan application process?", "Rating", null },
                    { 2, new DateTime(2025, 12, 1, 8, 49, 53, 533, DateTimeKind.Utc).AddTicks(9261), true, "How would you rate our customer service?", "Rating", null },
                    { 3, new DateTime(2025, 12, 1, 8, 49, 53, 533, DateTimeKind.Utc).AddTicks(9263), true, "How easy was it to use our loan management system?", "Rating", null }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "PasswordHash", "Role", "Status", "UpdatedAt" },
                values: new object[] { 1, new DateTime(2025, 12, 1, 8, 49, 53, 533, DateTimeKind.Utc).AddTicks(8858), "admin@loan.com", "", 0, 1, null });

            migrationBuilder.InsertData(
                table: "Admins",
                columns: new[] { "Id", "AdminName", "ContactNumber", "UserId" },
                values: new object[] { 1, "System Administrator", "", 1 });

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LoanVerifications_LoanApplicationId",
                table: "LoanVerifications",
                column: "LoanApplicationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LoanOfficers_EmployeeId",
                table: "LoanOfficers",
                column: "EmployeeId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HelpReports_AssignedToAdminId",
                table: "HelpReports",
                column: "AssignedToAdminId");

            migrationBuilder.CreateIndex(
                name: "IX_HelpReports_ReportedByUserId",
                table: "HelpReports",
                column: "ReportedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_AadharNumber",
                table: "Customers",
                column: "AadharNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_PANCard",
                table: "Customers",
                column: "PANCard",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BackgroundVerifications_LoanApplicationId",
                table: "BackgroundVerifications",
                column: "LoanApplicationId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_BackgroundVerifications_LoanOfficers_VerifiedByOfficerId",
                table: "BackgroundVerifications",
                column: "VerifiedByOfficerId",
                principalTable: "LoanOfficers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_HelpReports_Admins_AssignedToAdminId",
                table: "HelpReports",
                column: "AssignedToAdminId",
                principalTable: "Admins",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_HelpReports_Users_ReportedByUserId",
                table: "HelpReports",
                column: "ReportedByUserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LoanApplications_Customers_CustomerId",
                table: "LoanApplications",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LoanApplications_LoanOfficers_AssignedOfficerId",
                table: "LoanApplications",
                column: "AssignedOfficerId",
                principalTable: "LoanOfficers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_LoanVerifications_LoanOfficers_VerifiedByOfficerId",
                table: "LoanVerifications",
                column: "VerifiedByOfficerId",
                principalTable: "LoanOfficers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BackgroundVerifications_LoanOfficers_VerifiedByOfficerId",
                table: "BackgroundVerifications");

            migrationBuilder.DropForeignKey(
                name: "FK_HelpReports_Admins_AssignedToAdminId",
                table: "HelpReports");

            migrationBuilder.DropForeignKey(
                name: "FK_HelpReports_Users_ReportedByUserId",
                table: "HelpReports");

            migrationBuilder.DropForeignKey(
                name: "FK_LoanApplications_Customers_CustomerId",
                table: "LoanApplications");

            migrationBuilder.DropForeignKey(
                name: "FK_LoanApplications_LoanOfficers_AssignedOfficerId",
                table: "LoanApplications");

            migrationBuilder.DropForeignKey(
                name: "FK_LoanVerifications_LoanOfficers_VerifiedByOfficerId",
                table: "LoanVerifications");

            migrationBuilder.DropIndex(
                name: "IX_Users_Email",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_LoanVerifications_LoanApplicationId",
                table: "LoanVerifications");

            migrationBuilder.DropIndex(
                name: "IX_LoanOfficers_EmployeeId",
                table: "LoanOfficers");

            migrationBuilder.DropIndex(
                name: "IX_HelpReports_AssignedToAdminId",
                table: "HelpReports");

            migrationBuilder.DropIndex(
                name: "IX_HelpReports_ReportedByUserId",
                table: "HelpReports");

            migrationBuilder.DropIndex(
                name: "IX_Customers_AadharNumber",
                table: "Customers");

            migrationBuilder.DropIndex(
                name: "IX_Customers_PANCard",
                table: "Customers");

            migrationBuilder.DropIndex(
                name: "IX_BackgroundVerifications_LoanApplicationId",
                table: "BackgroundVerifications");

            migrationBuilder.DeleteData(
                table: "Admins",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "FeedbackQuestions",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "FeedbackQuestions",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "FeedbackQuestions",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CollateralVerification",
                table: "LoanVerifications");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "LoanVerifications");

            migrationBuilder.DropColumn(
                name: "DocumentVerification",
                table: "LoanVerifications");

            migrationBuilder.DropColumn(
                name: "EligibilityVerification",
                table: "LoanVerifications");

            migrationBuilder.DropColumn(
                name: "EligibleAmount",
                table: "LoanVerifications");

            migrationBuilder.DropColumn(
                name: "OfficerName",
                table: "LoanOfficers");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "LoanOfficers");

            migrationBuilder.DropColumn(
                name: "AddressProof",
                table: "LoanApplications");

            migrationBuilder.DropColumn(
                name: "EmploymentProof",
                table: "LoanApplications");

            migrationBuilder.DropColumn(
                name: "Remarks",
                table: "LoanApplications");

            migrationBuilder.DropColumn(
                name: "AssignedToAdminId",
                table: "HelpReports");

            migrationBuilder.DropColumn(
                name: "Priority",
                table: "HelpReports");

            migrationBuilder.DropColumn(
                name: "ReportedByUserId",
                table: "HelpReports");

            migrationBuilder.DropColumn(
                name: "ResolutionNotes",
                table: "HelpReports");

            migrationBuilder.DropColumn(
                name: "ResolvedDate",
                table: "HelpReports");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "FeedbackQuestions");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "FeedbackQuestions");

            migrationBuilder.DropColumn(
                name: "CurrentDebt",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "PANCard",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "AddressVerification",
                table: "BackgroundVerifications");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "BackgroundVerifications");

            migrationBuilder.DropColumn(
                name: "CreditScore",
                table: "BackgroundVerifications");

            migrationBuilder.DropColumn(
                name: "CreditScoreVerification",
                table: "BackgroundVerifications");

            migrationBuilder.DropColumn(
                name: "CriminalRecordVerification",
                table: "BackgroundVerifications");

            migrationBuilder.RenameColumn(
                name: "VerifiedByOfficerId",
                table: "LoanVerifications",
                newName: "AssignedOfficerId");

            migrationBuilder.RenameColumn(
                name: "IncomeVerification",
                table: "LoanVerifications",
                newName: "IsEligible");

            migrationBuilder.RenameIndex(
                name: "IX_LoanVerifications_VerifiedByOfficerId",
                table: "LoanVerifications",
                newName: "IX_LoanVerifications_AssignedOfficerId");

            migrationBuilder.RenameColumn(
                name: "Specialization",
                table: "LoanOfficers",
                newName: "FullName");

            migrationBuilder.RenameColumn(
                name: "UpdatedDate",
                table: "LoanApplications",
                newName: "ApprovalDate");

            migrationBuilder.RenameColumn(
                name: "IncomeProof",
                table: "LoanApplications",
                newName: "RejectionReason");

            migrationBuilder.RenameColumn(
                name: "DurationMonths",
                table: "LoanApplications",
                newName: "TenureMonths");

            migrationBuilder.RenameColumn(
                name: "AssignedOfficerId",
                table: "LoanApplications",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "AppliedDate",
                table: "LoanApplications",
                newName: "ApplicationDate");

            migrationBuilder.RenameIndex(
                name: "IX_LoanApplications_AssignedOfficerId",
                table: "LoanApplications",
                newName: "IX_LoanApplications_UserId");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "HelpReports",
                newName: "Content");

            migrationBuilder.RenameColumn(
                name: "ReportedDate",
                table: "HelpReports",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "SubmittedDate",
                table: "Feedbacks",
                newName: "SubmittedAt");

            migrationBuilder.RenameColumn(
                name: "EmploymentType",
                table: "Customers",
                newName: "PanNumber");

            migrationBuilder.RenameColumn(
                name: "CompanyName",
                table: "Customers",
                newName: "Occupation");

            migrationBuilder.RenameColumn(
                name: "VerifiedByOfficerId",
                table: "BackgroundVerifications",
                newName: "AssignedOfficerId");

            migrationBuilder.RenameIndex(
                name: "IX_BackgroundVerifications_VerifiedByOfficerId",
                table: "BackgroundVerifications",
                newName: "IX_BackgroundVerifications_AssignedOfficerId");

            migrationBuilder.RenameColumn(
                name: "ContactNumber",
                table: "Admins",
                newName: "FullName");

            migrationBuilder.RenameColumn(
                name: "AdminName",
                table: "Admins",
                newName: "AdminType");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Users",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Role",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "LoanVerifications",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "ApprovedInterestRate",
                table: "LoanVerifications",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<decimal>(
                name: "ApprovedAmount",
                table: "LoanVerifications",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VerificationCriteria",
                table: "LoanVerifications",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "EmployeeId",
                table: "LoanOfficers",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<DateTime>(
                name: "JoinDate",
                table: "LoanOfficers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "LoanApplications",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "LoanType",
                table: "LoanApplications",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<decimal>(
                name: "InterestRate",
                table: "LoanApplications",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "HelpReports",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "HelpReports",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Response",
                table: "Feedbacks",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "DisplayOrder",
                table: "FeedbackQuestions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "AadharNumber",
                table: "Customers",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "BackgroundVerifications",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "EmploymentVerification",
                table: "BackgroundVerifications",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddColumn<string>(
                name: "CreditScoreCheck",
                table: "BackgroundVerifications",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CriminalRecordCheck",
                table: "BackgroundVerifications",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DocumentStatus",
                table: "BackgroundVerifications",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_LoanVerifications_LoanApplicationId",
                table: "LoanVerifications",
                column: "LoanApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_BackgroundVerifications_LoanApplicationId",
                table: "BackgroundVerifications",
                column: "LoanApplicationId");

            migrationBuilder.AddForeignKey(
                name: "FK_BackgroundVerifications_LoanOfficers_AssignedOfficerId",
                table: "BackgroundVerifications",
                column: "AssignedOfficerId",
                principalTable: "LoanOfficers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LoanApplications_Customers_CustomerId",
                table: "LoanApplications",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LoanApplications_Users_UserId",
                table: "LoanApplications",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LoanVerifications_LoanOfficers_AssignedOfficerId",
                table: "LoanVerifications",
                column: "AssignedOfficerId",
                principalTable: "LoanOfficers",
                principalColumn: "Id");
        }
    }
}

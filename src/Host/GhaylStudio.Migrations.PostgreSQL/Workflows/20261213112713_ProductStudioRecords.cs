using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GhaylStudio.Migrations.PostgreSQL.Workflows;

/// <inheritdoc />
public partial class _20261213112713_ProductStudioRecords : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Intakes",
            schema: "workflows",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<string>(type: "text", nullable: false),
                RequestId = table.Column<Guid>(type: "uuid", nullable: false),
                SubmissionKey = table.Column<Guid>(type: "uuid", nullable: false),
                RequesterId = table.Column<Guid>(type: "uuid", nullable: false),
                FormId = table.Column<Guid>(type: "uuid", nullable: true),
                PreviousId = table.Column<Guid>(type: "uuid", nullable: true),
                CollectionId = table.Column<Guid>(type: "uuid", nullable: false),
                Edition = table.Column<int>(type: "integer", nullable: false),
                FieldsJson = table.Column<string>(type: "jsonb", nullable: false),
                CreatedOnUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                CreatedBy = table.Column<string>(type: "text", nullable: true),
                LastModifiedOnUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                LastModifiedBy = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Intakes", x => x.Id);
                table.UniqueConstraint("AK_Intakes_TenantId_Id", x => new { x.TenantId, x.Id });
                table.ForeignKey(
                    name: "FK_Intakes_Intakes_TenantId_FormId",
                    columns: x => new { x.TenantId, x.FormId },
                    principalSchema: "workflows",
                    principalTable: "Intakes",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Intakes_Intakes_TenantId_PreviousId",
                    columns: x => new { x.TenantId, x.PreviousId },
                    principalSchema: "workflows",
                    principalTable: "Intakes",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Intakes_Requests_TenantId_RequestId",
                    columns: x => new { x.TenantId, x.RequestId },
                    principalSchema: "workflows",
                    principalTable: "Requests",
                    principalColumns: new[] { "TenantId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Intakes_TenantId_CollectionId_Edition",
            schema: "workflows",
            table: "Intakes",
            columns: new[] { "TenantId", "CollectionId", "Edition" });

        migrationBuilder.CreateIndex(
            name: "IX_Intakes_TenantId_FormId",
            schema: "workflows",
            table: "Intakes",
            columns: new[] { "TenantId", "FormId" });

        migrationBuilder.CreateIndex(
            name: "IX_Intakes_TenantId_PreviousId",
            schema: "workflows",
            table: "Intakes",
            columns: new[] { "TenantId", "PreviousId" });

        migrationBuilder.CreateIndex(
            name: "IX_Intakes_TenantId_RequesterId_SubmissionKey",
            schema: "workflows",
            table: "Intakes",
            columns: new[] { "TenantId", "RequesterId", "SubmissionKey" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Intakes_TenantId_RequestId",
            schema: "workflows",
            table: "Intakes",
            columns: new[] { "TenantId", "RequestId" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Intakes",
            schema: "workflows");
    }
}

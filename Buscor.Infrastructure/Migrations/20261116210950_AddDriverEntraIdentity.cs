using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Buscor.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDriverEntraIdentity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "EntraObjectId",
                table: "Drivers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "EntraTenantId",
                table: "Drivers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Drivers_EntraTenantId_EntraObjectId",
                table: "Drivers",
                columns: new[] { "EntraTenantId", "EntraObjectId" },
                unique: true,
                filter: "[EntraTenantId] IS NOT NULL AND [EntraObjectId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Drivers_EntraTenantId_EntraObjectId",
                table: "Drivers");

            migrationBuilder.DropColumn(
                name: "EntraObjectId",
                table: "Drivers");

            migrationBuilder.DropColumn(
                name: "EntraTenantId",
                table: "Drivers");
        }
    }
}

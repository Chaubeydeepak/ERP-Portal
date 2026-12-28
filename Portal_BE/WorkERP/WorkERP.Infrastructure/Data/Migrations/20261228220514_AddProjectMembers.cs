using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorkERP.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddProjectMembers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProjectMembers",
                columns: table => new
                {
                    ProjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectMembers", x => new { x.ProjectId, x.UserId });
                    table.ForeignKey(
                        name: "FK_ProjectMembers_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProjectMembers_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProjectMembers_UserId",
                table: "ProjectMembers",
                column: "UserId");

            // People who already work in a project become its members, so nothing disappears for them:
            // whoever created it, and whoever created or received one of its tasks
            migrationBuilder.Sql("""
                INSERT INTO ProjectMembers (ProjectId, UserId)
                SELECT x.ProjectId, x.UserId
                  FROM (SELECT Id AS ProjectId, CreatedById AS UserId FROM Projects WHERE IsDeleted = 0
                        UNION
                        SELECT ProjectId, CreatedById FROM Tasks WHERE IsDeleted = 0
                        UNION
                        SELECT ProjectId, AssigneeId FROM Tasks WHERE IsDeleted = 0) x
                  JOIN Users u ON u.Id = x.UserId AND u.IsDeleted = 0
                  JOIN Projects p ON p.Id = x.ProjectId AND p.IsDeleted = 0
                 WHERE NOT EXISTS (SELECT 1 FROM UserRoles ur
                                    WHERE ur.UserId = u.Id AND ur.RoleId = 'a0000000-0000-0000-0000-000000000001')  -- Admins see everything
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProjectMembers");
        }
    }
}

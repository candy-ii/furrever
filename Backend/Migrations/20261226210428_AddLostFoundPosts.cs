using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddLostFoundPosts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LostFoundPostId",
                table: "Notifications",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "LostFoundPosts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatorId = table.Column<int>(type: "integer", nullable: false),
                    PetName = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    PhotoUrls = table.Column<List<string>>(type: "text[]", nullable: false),
                    City = table.Column<string>(type: "text", nullable: false),
                    State = table.Column<string>(type: "text", nullable: false),
                    Country = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LostFoundPosts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LostFoundPosts_Users_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_LostFoundPostId",
                table: "Notifications",
                column: "LostFoundPostId");

            migrationBuilder.CreateIndex(
                name: "IX_LostFoundPosts_CreatorId",
                table: "LostFoundPosts",
                column: "CreatorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_LostFoundPosts_LostFoundPostId",
                table: "Notifications",
                column: "LostFoundPostId",
                principalTable: "LostFoundPosts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_LostFoundPosts_LostFoundPostId",
                table: "Notifications");

            migrationBuilder.DropTable(
                name: "LostFoundPosts");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_LostFoundPostId",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "LostFoundPostId",
                table: "Notifications");
        }
    }
}

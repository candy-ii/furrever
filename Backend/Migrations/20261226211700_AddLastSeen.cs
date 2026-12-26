using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddLastSeen : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "LastSeen",
                table: "LostFoundPosts",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            // posts made before this get the day they were posted
            migrationBuilder.Sql("""UPDATE "LostFoundPosts" SET "LastSeen" = "CreatedAt"::date;""");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LastSeen",
                table: "LostFoundPosts");
        }
    }
}

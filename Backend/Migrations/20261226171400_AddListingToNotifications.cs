using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddListingToNotifications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // rejected applications used to be kept with status 2, while now rejecting one deletes it
            migrationBuilder.Sql("""DELETE FROM "Applications" WHERE "Status" = 2;""");

            migrationBuilder.AddColumn<int>(
                name: "ListingId",
                table: "Notifications",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_ListingId",
                table: "Notifications",
                column: "ListingId");

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_Listings_ListingId",
                table: "Notifications",
                column: "ListingId",
                principalTable: "Listings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_Listings_ListingId",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_ListingId",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "ListingId",
                table: "Notifications");
        }
    }
}

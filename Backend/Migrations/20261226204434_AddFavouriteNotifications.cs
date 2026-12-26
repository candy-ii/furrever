using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddFavouriteNotifications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FavouriteId",
                table: "Notifications",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_FavouriteId",
                table: "Notifications",
                column: "FavouriteId");

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_Favourites_FavouriteId",
                table: "Notifications",
                column: "FavouriteId",
                principalTable: "Favourites",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_Favourites_FavouriteId",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_FavouriteId",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "FavouriteId",
                table: "Notifications");
        }
    }
}

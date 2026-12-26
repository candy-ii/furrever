using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class LinkNotificationsToApplicationsAndReplies : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // older notifications about applications only know the pet and not the application, so they are cleared
            migrationBuilder.Sql("""DELETE FROM "Notifications" WHERE "DescriptionIndex" IN (1, 2);""");

            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_Listings_ListingId",
                table: "Notifications");

            migrationBuilder.RenameColumn(
                name: "ListingId",
                table: "Notifications",
                newName: "ReplyId");

            migrationBuilder.RenameIndex(
                name: "IX_Notifications_ListingId",
                table: "Notifications",
                newName: "IX_Notifications_ReplyId");

            migrationBuilder.AddColumn<int>(
                name: "ApplicationId",
                table: "Notifications",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_ApplicationId",
                table: "Notifications",
                column: "ApplicationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_Applications_ApplicationId",
                table: "Notifications",
                column: "ApplicationId",
                principalTable: "Applications",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_Replies_ReplyId",
                table: "Notifications",
                column: "ReplyId",
                principalTable: "Replies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_Applications_ApplicationId",
                table: "Notifications");

            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_Replies_ReplyId",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_ApplicationId",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "ApplicationId",
                table: "Notifications");

            migrationBuilder.RenameColumn(
                name: "ReplyId",
                table: "Notifications",
                newName: "ListingId");

            migrationBuilder.RenameIndex(
                name: "IX_Notifications_ReplyId",
                table: "Notifications",
                newName: "IX_Notifications_ListingId");

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_Listings_ListingId",
                table: "Notifications",
                column: "ListingId",
                principalTable: "Listings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}

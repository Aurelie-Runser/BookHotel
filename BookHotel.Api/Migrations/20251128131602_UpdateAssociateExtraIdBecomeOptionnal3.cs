using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookHotel.Api.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAssociateExtraIdBecomeOptionnal3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Associate_Extra_AssociateExtraId",
                table: "Associate");

            migrationBuilder.AddForeignKey(
                name: "FK_Associate_Extra_AssociateExtraId",
                table: "Associate",
                column: "AssociateExtraId",
                principalTable: "Extra",
                principalColumn: "ExtraId",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Associate_Extra_AssociateExtraId",
                table: "Associate");

            migrationBuilder.AddForeignKey(
                name: "FK_Associate_Extra_AssociateExtraId",
                table: "Associate",
                column: "AssociateExtraId",
                principalTable: "Extra",
                principalColumn: "ExtraId");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookHotel.Api.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAssociateExtraIdBecomeOptionnal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Associate_Extra_AssociateExtraId",
                table: "Associate");

            migrationBuilder.AlterColumn<int>(
                name: "AssociateExtraId",
                table: "Associate",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddForeignKey(
                name: "FK_Associate_Extra_AssociateExtraId",
                table: "Associate",
                column: "AssociateExtraId",
                principalTable: "Extra",
                principalColumn: "ExtraId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Associate_Extra_AssociateExtraId",
                table: "Associate");

            migrationBuilder.AlterColumn<int>(
                name: "AssociateExtraId",
                table: "Associate",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Associate_Extra_AssociateExtraId",
                table: "Associate",
                column: "AssociateExtraId",
                principalTable: "Extra",
                principalColumn: "ExtraId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}

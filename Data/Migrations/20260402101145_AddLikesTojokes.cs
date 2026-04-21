using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace anithaapp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddLikesTojokes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "like",
                table: "jokes",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "like",
                table: "jokes");
        }
    }
}

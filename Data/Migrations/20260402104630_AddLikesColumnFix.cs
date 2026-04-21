using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace anithaapp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddLikesColumnFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "like",
                table: "jokes",
                newName: "likes");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "likes",
                table: "jokes",
                newName: "like");
        }
    }
}

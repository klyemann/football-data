using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace football_data.Migrations
{
    /// <inheritdoc />
    public partial class RenameExtraTimeHome : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ExraTimeHome",
                table: "Fixtures",
                newName: "ExtraTimeHome");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ExtraTimeHome",
                table: "Fixtures",
                newName: "ExraTimeHome");
        }
    }
}

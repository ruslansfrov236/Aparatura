using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace aparatura.data.Migrations
{
    /// <inheritdoc />
    public partial class mg_10 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DisplayValueType",
                table: "DisplayValue",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DisplayValueType",
                table: "DisplayValue");
        }
    }
}

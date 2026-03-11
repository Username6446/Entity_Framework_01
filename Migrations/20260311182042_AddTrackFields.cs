using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Project4_Music.Migrations
{
    /// <inheritdoc />
    public partial class AddTrackFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Tracks",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CountOfListining", "Rating", "Text" },
                values: new object[] { 150, 5, "I'm tired of being what you want me to be..." });

            migrationBuilder.UpdateData(
                table: "Tracks",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CountOfListining", "Rating", "Text" },
                values: new object[] { 85, 4, "I can't feel the way I did before..." });

            migrationBuilder.UpdateData(
                table: "Tracks",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CountOfListining", "Rating", "Text" },
                values: new object[] { 300, 5, "Here come old flat top, he come grooving up slowly..." });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Tracks",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CountOfListining", "Rating", "Text" },
                values: new object[] { 0, 0, "Some lyrics here..." });

            migrationBuilder.UpdateData(
                table: "Tracks",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CountOfListining", "Rating", "Text" },
                values: new object[] { 0, 0, "Some lyrics here..." });

            migrationBuilder.UpdateData(
                table: "Tracks",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CountOfListining", "Rating", "Text" },
                values: new object[] { 0, 0, "Some lyrics here..." });
        }
    }
}

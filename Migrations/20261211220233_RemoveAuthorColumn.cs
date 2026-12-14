using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookManagementApi.Migrations
{
    /// <inheritdoc />
    public partial class RemoveAuthorColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Author",
                table: "books");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Author",
                table: "books",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
            
            // this reconstructs the author names using the foreign key relationship.
            // it restores the current author names,
            // although not necessarily their historical values
            // if they have subsequently changed
            migrationBuilder.Sql("""
                                 UPDATE books
                                 SET Author = (
                                    SELECT Name
                                    FROM Authors
                                    WHERE Authors.Id = books.AuthorId
                                 );
                                 """);
        }
    }
}

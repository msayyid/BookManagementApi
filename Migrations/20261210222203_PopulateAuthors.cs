using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookManagementApi.Migrations
{
    /// <inheritdoc />
    public partial class PopulateAuthors : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // insert one author record for each distinct author name
            migrationBuilder.Sql("""
                INSERT INTO Authors (Name)
                SELECT DISTINCT Author FROM books; 
                """);
            
            // match each book with its corresponding author
            // and populate the AuthorId foreign key
            migrationBuilder.Sql("""
                                 UPDATE books
                                 SET AuthorId = (
                                     SELECT Id
                                     FROM Authors
                                     WHERE Authors.Name = books.Author);
                                 """);

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // intentionally prevent rollback because reversing this
            // data migration could result in the loss fo author records
            // question!!!!
            throw new NotSupportedException(
                "This data migration cannot be safely reversed");

        }
    }
}

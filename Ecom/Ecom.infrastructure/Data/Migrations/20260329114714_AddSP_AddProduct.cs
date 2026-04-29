using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ecom.infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSP_AddProduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                 CREATE OR ALTER PROCEDURE SP_AddProduct
                    @Name NVARCHAR(255),
                    @Description NVARCHAR(MAX),
                    @OldPrice DECIMAL(18,2),
                    @NewPrice DECIMAL(18,2),
                    @CategoryId INT,
                    @NewProductId INT OUTPUT
            AS
            BEGIN
                SET NOCOUNT ON;

                INSERT INTO [dbo].[Products] ([Name], [Description], [OldPrice], [NewPrice], [CategoryId])
                VALUES (@Name, @Description, @OldPrice, @NewPrice, @CategoryId);

                SET @NewProductId = SCOPE_IDENTITY();
            END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS SP_AddProduct");
        }
    }
}
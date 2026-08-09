using Microsoft.EntityFrameworkCore.Migrations;

namespace GhajariFinancialDepartmentProject.Persistence.SQLViews.PermissionConnectedFromViewStoreProcedure
{
    public partial class PermissionConnectedFromViewStoreProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE PROC PermissionConnectedFromViewStoreProcedure 
			                     @Number_Of_Query smallint ,
			                     @Id nvarchar(450)=null ,
			                     @PermissionId nvarchar(450)=null,
			                     @PermissionDetailId nvarchar(450)=null,
			                     @EnglishName nvarchar(50)=null,
			                     @PersianName nvarchar(50)=null,
			                     @EnglishName_PermissionDetails nvarchar(50)=null,
			                     @PersianName_PermissionDetails nvarchar(50)=null
			                     AS
			                     IF(@Number_Of_Query = 1) BEGIN SELECT * FROM PermissionConnectedTogetherFROMView  END
			                     ELSE IF(@Number_Of_Query = 2) BEGIN SELECT * FROM PermissionConnectedTogetherFROMView WHERE Id=@Id END
			                        ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}

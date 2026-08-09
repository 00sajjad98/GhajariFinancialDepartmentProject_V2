using Microsoft.EntityFrameworkCore.Migrations;

namespace GhajariFinancialDepartmentProject.Persistence.SQLViews.UserPermissionFROMview
{
    public partial class UserPermissionFROMview : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE PROC UserPermissionFROMview 
			                     @Number_Of_Query smallint ,
			                     @Id nvarchar(450)=null 
			                     AS
			                     IF(@Number_Of_Query = 1) BEGIN SELECT * FROM UserPermissionsView WHERE IsHide = 'false' END
			                     ELSE IF(@Number_Of_Query = 2) BEGIN SELECT * FROM UserPermissionsView WHERE UserId=@Id AND IsHide='false' END
			                    ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}

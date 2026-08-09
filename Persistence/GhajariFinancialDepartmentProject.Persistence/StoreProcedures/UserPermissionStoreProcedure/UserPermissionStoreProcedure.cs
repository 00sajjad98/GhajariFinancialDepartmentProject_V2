using Microsoft.EntityFrameworkCore.Migrations;

namespace GhajariFinancialDepartmentProject.Persistence.StoreProcedures.UserPermissionStoreProcedure
{
    public partial class UserPermissionStoreProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.Sql(@"CREATE PROC UserPermissionStoreProcedure 
			                     @Number_Of_Query smallint ,
			                     @Id nvarchar(450)=null ,
			                     @DateCreated datetime2(7)=null ,
			                     @DateModified datetime2(7)=null ,
			                     @IsHide bit=false ,
			                     @DateOfHiding datetime2(7)=null ,
			                     @CreatedDataBy nvarchar(50)=null ,
			                     @ModifiedDataBy nvarchar(50)=null ,
			                     @FirstExtraProperty nvarchar(200)=null ,
			                     @SecondExtraProperty nvarchar(200)=null ,
			                     @ThirdExtraProperty nvarchar(200)=null ,
			                     @FourthExtraProperty nvarchar(200)=null ,
			                     @FifthExtraProperty nvarchar(200)=null ,
			                     @PermissionId nvarchar(450)=null,
			                     @UserId nvarchar(450)=null
			                     AS
			                     IF(@Number_Of_Query = 1) BEGIN SELECT * FROM UserPermissions WHERE IsHide = 'false' END
			                     ELSE IF(@Number_Of_Query = 2) BEGIN SELECT * FROM UserPermissions WHERE Id=@Id AND IsHide = 'false' END
			                     ELSE IF(@Number_Of_Query = 3) BEGIN INSERT INTO UserPermissions (Id,DateCreated,DateModified,IsHide,DateOfHiding,CreatedDataBy,ModifiedDataBy,FirstExtraProperty,SecondExtraProperty,ThirdExtraProperty,FourthExtraProperty,FifthExtraProperty,PermissionId,UserId) VALUES (@Id,@DateCreated,@DateModified,@IsHide,@DateOfHiding,@CreatedDataBy,@ModifiedDataBy,@FirstExtraProperty,@SecondExtraProperty,@ThirdExtraProperty,@FourthExtraProperty,@FifthExtraProperty,@PermissionId,@UserId) END
			                     ELSE IF(@Number_Of_Query = 4) BEGIN UPDATE UserPermissions SET  Id=@Id,DateCreated=@DateCreated,DateModified=@DateModified,IsHide=@IsHide,DateOfHiding=@DateOfHiding,CreatedDataBy=@CreatedDataBy,ModifiedDataBy=@ModifiedDataBy,FirstExtraProperty=@FirstExtraProperty,SecondExtraProperty=@SecondExtraProperty,ThirdExtraProperty=@ThirdExtraProperty,FourthExtraProperty=@FourthExtraProperty,FifthExtraProperty=@FifthExtraProperty,PermissionId=@PermissionId,UserId=@UserId WHERE Id=@Id END
			                     ELSE IF(@Number_Of_Query = 5) BEGIN DELETE FROM UserPermissions WHERE  Id=@Id END
			                     ELSE IF(@Number_Of_Query = 6) BEGIN SELECT * FROM UserPermissions WHERE UserId=@UserId AND IsHide = 'false' END
			                     ELSE IF(@Number_Of_Query = 7) BEGIN UPDATE UserPermissions SET IsHide='true' WHERE UserId=@UserId AND PermissionId=@PermissionId END
			                        ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}

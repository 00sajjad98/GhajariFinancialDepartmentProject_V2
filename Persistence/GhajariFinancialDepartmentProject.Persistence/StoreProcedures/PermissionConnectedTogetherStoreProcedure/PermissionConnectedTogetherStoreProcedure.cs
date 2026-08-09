using Microsoft.EntityFrameworkCore.Migrations;

namespace GhajariFinancialDepartmentProject.Persistence.StoreProcedures.PermissionConnectedTogetherStoreProcedure
{
    public partial class PermissionConnectedTogetherStoreProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE PROC PermissionConnectedTogetherStoreProcedure 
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
			                     @PermissionDetailId nvarchar(450)=null
			                     AS
			                     IF(@Number_Of_Query = 1) BEGIN SELECT * FROM PermissionConnectedTogethers WHERE IsHide = 'false' END
			                     ELSE IF(@Number_Of_Query = 2) BEGIN SELECT * FROM PermissionConnectedTogethers WHERE Id=@Id AND IsHide = 'false' END
			                     ELSE IF(@Number_Of_Query = 3) BEGIN INSERT INTO PermissionConnectedTogethers (Id,DateCreated,DateModified,IsHide,DateOfHiding,CreatedDataBy,ModifiedDataBy,FirstExtraProperty,SecondExtraProperty,ThirdExtraProperty,FourthExtraProperty,FifthExtraProperty,PermissionId,PermissionDetailId) VALUES (@Id,@DateCreated,@DateModified,@IsHide,@DateOfHiding,@CreatedDataBy,@ModifiedDataBy,@FirstExtraProperty,@SecondExtraProperty,@ThirdExtraProperty,@FourthExtraProperty,@FifthExtraProperty,@PermissionId,@PermissionDetailId) END
			                     ELSE IF(@Number_Of_Query = 4) BEGIN UPDATE PermissionConnectedTogethers SET  Id=@Id,DateCreated=@DateCreated,DateModified=@DateModified,IsHide=@IsHide,DateOfHiding=@DateOfHiding,CreatedDataBy=@CreatedDataBy,ModifiedDataBy=@ModifiedDataBy,FirstExtraProperty=@FirstExtraProperty,SecondExtraProperty=@SecondExtraProperty,ThirdExtraProperty=@ThirdExtraProperty,FourthExtraProperty=@FourthExtraProperty,FifthExtraProperty=@FifthExtraProperty,PermissionId = @PermissionId ,PermissionDetailId = @PermissionDetailId WHERE Id=@Id END
			                     ELSE IF(@Number_Of_Query = 5) BEGIN DELETE FROM PermissionConnectedTogethers WHERE  Id=@Id END
			                     ELSE IF(@Number_Of_Query = 6) BEGIN SELECT * FROM PermissionConnectedTogethers WHERE PermissionId=@PermissionId AND IsHide = 'false' END
			                     ELSE IF(@Number_Of_Query = 7) BEGIN DELETE FROM PermissionConnectedTogethers WHERE  PermissionId=@PermissionId AND PermissionDetailId= @PermissionDetailId END
			                        ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }

}

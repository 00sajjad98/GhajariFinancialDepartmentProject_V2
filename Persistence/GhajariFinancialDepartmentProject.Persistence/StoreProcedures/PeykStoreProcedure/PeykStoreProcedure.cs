using Microsoft.EntityFrameworkCore.Migrations;

namespace GhajariFinancialDepartmentProject.Persistence.StoreProcedures.PeykStoreProcedure
{
    public partial class PeykStoreProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE PROC PeykStoreProcedure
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
			                     @Name nvarchar(450)=null,
			                     @PhoneNumber nvarchar(50)=null,
                                  
			                     @SepidzId int = 0,
			                     @IsActive bit=false,
			                     @ImageName nvarchar(50)=null
			                     AS
			                     IF(@Number_Of_Query = 1) BEGIN SELECT * FROM Peyks WHERE IsHide = 'false' END
			                     ELSE IF(@Number_Of_Query = 2) BEGIN SELECT * FROM Peyks WHERE Id=@Id AND IsHide = 'false' END
			                     ELSE IF(@Number_Of_Query = 3) BEGIN INSERT INTO Peyks (Id,DateCreated,DateModified,IsHide,DateOfHiding,CreatedDataBy,ModifiedDataBy,FirstExtraProperty,SecondExtraProperty,ThirdExtraProperty,FourthExtraProperty,FifthExtraProperty,Name,PhoneNumber,SepidzId,IsActive,ImageName) VALUES (@Id,@DateCreated,@DateModified,@IsHide,@DateOfHiding,@CreatedDataBy,@ModifiedDataBy,@FirstExtraProperty,@SecondExtraProperty,@ThirdExtraProperty,@FourthExtraProperty,@FifthExtraProperty,@Name,@PhoneNumber,@SepidzId,@IsActive,@ImageName) END
			                     ELSE IF(@Number_Of_Query = 4) BEGIN UPDATE Peyks SET  Id=@Id,DateCreated=@DateCreated,DateModified=@DateModified,IsHide=@IsHide,DateOfHiding=@DateOfHiding,CreatedDataBy=@CreatedDataBy,ModifiedDataBy=@ModifiedDataBy,FirstExtraProperty=@FirstExtraProperty,SecondExtraProperty=@SecondExtraProperty,ThirdExtraProperty=@ThirdExtraProperty,FourthExtraProperty=@FourthExtraProperty,FifthExtraProperty=@FifthExtraProperty,Name=@Name,PhoneNumber=@PhoneNumber ,SepidzId=@SepidzId,IsActive = @IsActive , ImageName = @ImageName  WHERE Id=@Id END
			                     ELSE IF(@Number_Of_Query = 5) BEGIN DELETE FROM Peyks WHERE  Id=@Id END
			                        ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }

}

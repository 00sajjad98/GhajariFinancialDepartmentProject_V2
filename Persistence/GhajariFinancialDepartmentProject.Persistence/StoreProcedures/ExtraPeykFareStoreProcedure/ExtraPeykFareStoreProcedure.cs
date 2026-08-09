using Microsoft.EntityFrameworkCore.Migrations;

namespace GhajariFinancialDepartmentProject.Persistence.StoreProcedures.ExtraPeykFareStoreProcedure
{
    public partial class ExtraPeykFareStoreProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE PROC ExtraPeykFareStoreProcedure
			                     @Number_Of_Query smallint = 1 ,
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

			                     @PeykId nvarchar(450)=null,
								 @PeykName nvarchar(450)=null,
								 @Amount bigint = 0 , 
								 @GetIt bit=false
			                     AS
			                     IF(@Number_Of_Query = 1) BEGIN SELECT * FROM ExtraPeykFare WHERE IsHide = 'false' END
			                     ELSE IF(@Number_Of_Query = 2) BEGIN SELECT * FROM ExtraPeykFare WHERE Id=@Id AND IsHide = 'false' END
			                     ELSE IF(@Number_Of_Query = 3) BEGIN INSERT INTO ExtraPeykFare (Id,DateCreated,DateModified,IsHide,DateOfHiding,CreatedDataBy,ModifiedDataBy,FirstExtraProperty,SecondExtraProperty,ThirdExtraProperty,FourthExtraProperty,FifthExtraProperty,PeykId,PeykName,Amount,GetIt) VALUES(@Id,@DateCreated,@DateModified,@IsHide,@DateOfHiding,@CreatedDataBy,@ModifiedDataBy,@FirstExtraProperty,@SecondExtraProperty,@ThirdExtraProperty,@FourthExtraProperty,@FifthExtraProperty,@PeykId,@PeykName,@Amount,@GetIt) END
			                     ELSE IF(@Number_Of_Query = 4) BEGIN UPDATE ExtraPeykFare SET  Id=@Id,DateCreated=@DateCreated,DateModified=@DateModified,IsHide=@IsHide,DateOfHiding=@DateOfHiding,CreatedDataBy=@CreatedDataBy,ModifiedDataBy=@ModifiedDataBy,FirstExtraProperty=@FirstExtraProperty,SecondExtraProperty=@SecondExtraProperty,ThirdExtraProperty=@ThirdExtraProperty,FourthExtraProperty=@FourthExtraProperty,FifthExtraProperty=@FifthExtraProperty,PeykId=@PeykId ,PeykName=@PeykName,Amount=@Amount,GetIt=@GetIt WHERE Id=@Id END
			                     ELSE IF(@Number_Of_Query = 5) BEGIN DELETE FROM ExtraPeykFare WHERE  Id=@Id END
			                        ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}

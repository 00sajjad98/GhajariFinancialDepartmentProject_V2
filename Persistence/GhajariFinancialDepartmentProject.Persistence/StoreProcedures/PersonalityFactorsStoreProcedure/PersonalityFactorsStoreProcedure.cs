using Microsoft.EntityFrameworkCore.Migrations;

namespace GhajariFinancialDepartmentProject.Persistence.StoreProcedures.PersonalityFactorsStoreProcedure
{
    public partial class PersonalityFactorsStoreProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE PROC PersonalityFactorsStoreProcedure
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
								 @SepidzId int = 0 , 
								 @CustomerId nvarchar(450)=null,
								 @CustomerName nvarchar(50)=null,
								 @Price bigint = 0,
								 @ReceptionId nvarchar(450) = null
			                     AS
			                     IF(@Number_Of_Query = 1) BEGIN SELECT * FROM PersonalityFatctors WHERE IsHide = 'false' END
			                     ELSE IF(@Number_Of_Query = 2) BEGIN SELECT * FROM PersonalityFatctors WHERE Id=@Id AND IsHide = 'false' END
			                     ELSE IF(@Number_Of_Query = 3) BEGIN INSERT INTO PersonalityFatctors (Id,DateCreated,DateModified,IsHide,DateOfHiding,CreatedDataBy,ModifiedDataBy,FirstExtraProperty,SecondExtraProperty,ThirdExtraProperty,FourthExtraProperty,FifthExtraProperty,PeykId,SepidzId,CustomerId,CustomerName,Price,ReceptionId) VALUES (@Id,@DateCreated,@DateModified,@IsHide,@DateOfHiding,@CreatedDataBy,@ModifiedDataBy,@FirstExtraProperty,@SecondExtraProperty,@ThirdExtraProperty,@FourthExtraProperty,@FifthExtraProperty,@PeykId,@SepidzId,@CustomerId,@CustomerName,@Price,@ReceptionId) END
			                     ELSE IF(@Number_Of_Query = 4) BEGIN UPDATE PersonalityFatctors SET  Id=@Id,DateCreated=@DateCreated,DateModified=@DateModified,IsHide=@IsHide,DateOfHiding=@DateOfHiding,CreatedDataBy=@CreatedDataBy,ModifiedDataBy=@ModifiedDataBy,FirstExtraProperty=@FirstExtraProperty,SecondExtraProperty=@SecondExtraProperty,ThirdExtraProperty=@ThirdExtraProperty,FourthExtraProperty=@FourthExtraProperty,FifthExtraProperty=@FifthExtraProperty,PeykId =@PeykId ,SepidzId=@SepidzId,CustomerId=@CustomerId,CustomerName=@CustomerName , Price = @Price ,ReceptionId = @ReceptionId  WHERE Id=@Id END
			                     ELSE IF(@Number_Of_Query = 5) BEGIN DELETE FROM PersonalityFatctors WHERE  Id=@Id END
                                 ELSE IF(@Number_Of_Query = 6) BEGIN SELECT *  FROM PersonalityFatctors WHERE FirstExtraProperty= 1 AND CONVERT(date, DateCreated) = @DateCreated END
			                        ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

namespace GhajariFinancialDepartmentProject.Persistence.StoreProcedures.CustomerDebtorORCreditorStoreProcedure
{
    public partial class CustomerDebtorORCreditorStoreProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE PROC CustomerDebtorORCreditorStoreProcedure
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

			                     @CustomerId nvarchar(450)=null,
								 @Amount bigint = 0 , 
								 @Description nvarchar(450)=null,
								 @IsDebtor bit=false,
								 @IsCheckout bit = false,
								 @UserId nvarchar(450) = null
			                     AS
			                     IF(@Number_Of_Query = 1) BEGIN SELECT * FROM CustomerCreditorOrDebtors WHERE IsHide = 'false' END
			                     ELSE IF(@Number_Of_Query = 2) BEGIN SELECT * FROM CustomerCreditorOrDebtors WHERE Id=@Id AND IsHide = 'false' END
			                     ELSE IF(@Number_Of_Query = 3) BEGIN INSERT INTO CustomerCreditorOrDebtors (Id,DateCreated,DateModified,IsHide,DateOfHiding,CreatedDataBy,ModifiedDataBy,FirstExtraProperty,SecondExtraProperty,ThirdExtraProperty,FourthExtraProperty,FifthExtraProperty,CustomerId,Amount,Description,IsDebtor,IsCheckout,UserId) VALUES (@Id,@DateCreated,@DateModified,@IsHide,@DateOfHiding,@CreatedDataBy,@ModifiedDataBy,@FirstExtraProperty,@SecondExtraProperty,@ThirdExtraProperty,@FourthExtraProperty,@FifthExtraProperty,@CustomerId,@Amount,@Description,@IsDebtor,@IsCheckout,@UserId) END
			                     ELSE IF(@Number_Of_Query = 4) BEGIN UPDATE CustomerCreditorOrDebtors SET  Id=@Id,DateCreated=@DateCreated,DateModified=@DateModified,IsHide=@IsHide,DateOfHiding=@DateOfHiding,CreatedDataBy=@CreatedDataBy,ModifiedDataBy=@ModifiedDataBy,FirstExtraProperty=@FirstExtraProperty,SecondExtraProperty=@SecondExtraProperty,ThirdExtraProperty=@ThirdExtraProperty,FourthExtraProperty=@FourthExtraProperty,FifthExtraProperty=@FifthExtraProperty,CustomerId =@CustomerId ,Amount=@Amount,Description=@Description,IsDebtor=@IsDebtor , IsCheckout = @IsCheckout ,UserId = @UserId  WHERE Id=@Id END
			                     ELSE IF(@Number_Of_Query = 5) BEGIN DELETE FROM CustomerCreditorOrDebtors WHERE  Id=@Id END
			                     ELSE IF(@Number_Of_Query = 6) BEGIN SELECT * FROM CustomerCreditorOrDebtors WHERE  IsHide = 'false' AND 
                                 FirstExtraProperty=@FirstExtraProperty AND SecondExtraProperty=@SecondExtraProperty AND ThirdExtraProperty =@ThirdExtraProperty END
			                     ELSE IF(@Number_Of_Query = 7) BEGIN SELECT * FROM CustomerCreditorOrDebtors WHERE  IsHide = 'false' AND 
                                 FirstExtraProperty=@FirstExtraProperty AND SecondExtraProperty=@SecondExtraProperty AND IsDebtor = @IsDebtor END
			                     ELSE IF(@Number_Of_Query = 8) BEGIN SELECT * FROM CustomerCreditorOrDebtors WHERE  IsHide = 'false' AND 
                               CONVERT(date, DateCreated) = @DateCreated  END
			                        ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }

}

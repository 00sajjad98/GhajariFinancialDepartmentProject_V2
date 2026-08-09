using Microsoft.EntityFrameworkCore.Migrations;

namespace GhajariFinancialDepartmentProject.Persistence.StoreProcedures.DepositPaymentStoreProcedure
{
    public partial class DepositPaymentStoreProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE PROC DepositPaymentStoreProcedure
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
			                     @PekyId nvarchar(450),
								 @SepidzId int = 0 , 
								 @CustomerId nvarchar(450)=null,
								 @CustomerName nvarchar(50)=null,
								 @AmountPayment bigint = 0,
								 @PersianDate DATETIME2(7) = null,
								 @PaymentMethod nvarchar(50)=null,
								 @PeykSettlementId nvarchar(450),
								 @IsDepositedToSamanBank bit = false
			                     AS
			                     IF(@Number_Of_Query = 1) BEGIN SELECT * FROM DepositPayments WHERE IsHide = 'false' END
			                     ELSE IF(@Number_Of_Query = 2) BEGIN SELECT * FROM DepositPayments WHERE Id=@Id AND IsHide = 'false' END
			                     ELSE IF(@Number_Of_Query = 3) BEGIN INSERT INTO DepositPayments (Id,DateCreated,DateModified,IsHide,DateOfHiding,CreatedDataBy,ModifiedDataBy,FirstExtraProperty,SecondExtraProperty,ThirdExtraProperty,FourthExtraProperty,FifthExtraProperty,PekyId,SepidzId,CustomerId,CustomerName,AmountPayment,PersianDate,PaymentMethod,PeykSettlementId,IsDepositedToSamanBank) VALUES (@Id,@DateCreated,@DateModified,@IsHide,@DateOfHiding,@CreatedDataBy,@ModifiedDataBy,@FirstExtraProperty,@SecondExtraProperty,@ThirdExtraProperty,@FourthExtraProperty,@FifthExtraProperty,@PekyId,@SepidzId,@CustomerId,@CustomerName,@AmountPayment,@PersianDate,@PaymentMethod,@PeykSettlementId,@IsDepositedToSamanBank) END
			                     ELSE IF(@Number_Of_Query = 4) BEGIN UPDATE DepositPayments SET  Id=@Id,DateCreated=@DateCreated,DateModified=@DateModified,IsHide=@IsHide,DateOfHiding=@DateOfHiding,CreatedDataBy=@CreatedDataBy,ModifiedDataBy=@ModifiedDataBy,FirstExtraProperty=@FirstExtraProperty,SecondExtraProperty=@SecondExtraProperty,ThirdExtraProperty=@ThirdExtraProperty,FourthExtraProperty=@FourthExtraProperty,FifthExtraProperty=@FifthExtraProperty,PekyId =@PekyId ,SepidzId=@SepidzId,CustomerId=@CustomerId,CustomerName=@CustomerName , AmountPayment = @AmountPayment , PersianDate = @PersianDate ,PaymentMethod = @PaymentMethod , PeykSettlementId = @PeykSettlementId , IsDepositedToSamanBank = @IsDepositedToSamanBank WHERE Id=@Id END
			                     ELSE IF(@Number_Of_Query = 5) BEGIN DELETE FROM DepositPayments WHERE  Id=@Id END
			                     ELSE IF(@Number_Of_Query = 6) BEGIN SELECT * FROM DepositPayments WHERE  CONVERT(date, DateCreated) = @DateCreated END

			                        ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }

}

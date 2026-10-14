using Microsoft.EntityFrameworkCore.Migrations;

namespace GhajariFinancialDepartmentProject.Persistence.StoreProcedures.CustomerDebtReciveStoreProcedure
{
    public partial class CustomerDebtReciveStoreProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE PROC CustomerDebtReciveStoreProcedure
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

			                     @PeykId nvarchar(450)=null,
			                     @SepidzId int = 0,
			                     @CustomerId nvarchar(450)=null,
			                     @CustomerName nvarchar(50)=null,
								 @AmountPayment bigint = 0 ,
								 @PersianDate datetime2(7) = null,
								 @PaymentMethod nvarchar(50)=null,
								 @PeykSettlementId nvarchar(450)=null

			                     AS
			                     IF(@Number_Of_Query = 1) BEGIN SELECT * FROM CustomerDebtRecives WHERE IsHide = 'false' END
			                     ELSE IF(@Number_Of_Query = 2) BEGIN SELECT * FROM CustomerDebtRecives WHERE Id=@Id AND IsHide = 'false' END
			                     ELSE IF(@Number_Of_Query = 3) BEGIN INSERT INTO CustomerDebtRecives (Id,DateCreated,DateModified,IsHide,DateOfHiding,CreatedDataBy,ModifiedDataBy,FirstExtraProperty,SecondExtraProperty,ThirdExtraProperty,FourthExtraProperty,FifthExtraProperty,PeykId,SepidzId,CustomerId,CustomerName,AmountPayment,PersianDate,PaymentMethod,PeykSettlementId) VALUES (@Id,@DateCreated,@DateModified,@IsHide,@DateOfHiding,@CreatedDataBy,@ModifiedDataBy,@FirstExtraProperty,@SecondExtraProperty,@ThirdExtraProperty,@FourthExtraProperty,@FifthExtraProperty,@PeykId,@SepidzId,@CustomerId,@CustomerName,@AmountPayment,@PersianDate,@PaymentMethod,@PeykSettlementId) END
			                     ELSE IF(@Number_Of_Query = 4) BEGIN UPDATE CustomerDebtRecives SET  Id=@Id,DateCreated=@DateCreated,DateModified=@DateModified,IsHide=@IsHide,DateOfHiding=@DateOfHiding,CreatedDataBy=@CreatedDataBy,ModifiedDataBy=@ModifiedDataBy,FirstExtraProperty=@FirstExtraProperty,SecondExtraProperty=@SecondExtraProperty,ThirdExtraProperty=@ThirdExtraProperty,FourthExtraProperty=@FourthExtraProperty,FifthExtraProperty=@FifthExtraProperty,PeykId=@PeykId,SepidzId=@SepidzId,CustomerId=@CustomerId,CustomerName=@CustomerName,AmountPayment=@AmountPayment,PersianDate=@PersianDate,PaymentMethod=@PaymentMethod,PeykSettlementId=@PeykSettlementId WHERE Id=@Id END
			                     ELSE IF(@Number_Of_Query = 5) BEGIN DELETE FROM CustomerDebtRecives WHERE  Id=@Id END
								 ELSE IF(@Number_Of_Query = 6) BEGIN SELECT * FROM CustomerDebtRecives WHERE  PeykId=@PeykId AND CONVERT(date, DateCreated) = @DateCreated END
                                 ELSE IF(@Number_Of_Query = 7) BEGIN SELECT * FROM CustomerDebtRecives WHERE CONVERT(date, DateCreated) = @DateCreated END
                                 ELSE IF(@Number_Of_Query = 8) BEGIN SELECT * FROM CustomerDebtRecives WHERE SecondExtraProperty=@SecondExtraProperty  END
                                 ELSE IF(@Number_Of_Query = 9) BEGIN SELECT * FROM CustomerDebtRecives WHERE  PeykId=@PeykId AND PeykSettlementId=@PeykSettlementId END

			                        ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }

}

using Microsoft.EntityFrameworkCore.Migrations;

namespace GhajariFinancialDepartmentProject.Persistence.StoreProcedures.PeykSettlementStoreProcedure
{
    public partial class PeykSettlementStoreProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE PROC PeykSettlementStoreProcedure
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
			                     @PeykId nvarchar(450) = null,
			                     @PersianDate DATETIME2(7) = null,
			                     @TotalSepidzFactor bigint = 0,
			                     @TotalPOSMachine bigint = 0,
			                     @UserId NVARCHAR(450) = null,
			                     @HaveALunch int = 0,
			                     @AmountFare bigint = 0,
			                     @AmountOfBuy bigint = 0,
			                     @Result bigint = 0,
			                     @TotalNextDayPayment bigint = 0,
			                     @TotalOnlinePayment bigint = 0,
			                     @TotalPayMoney bigint = 0,
			                     @TotalReviceMoney bigint = 0,
			                     @TotalVariziPayment bigint = 0,
								 @AmountOfPersonalityFish bigint =0,
								 @PeykDebtRecive bigint = 0 , 
								 @PeykDebtPayment bigint = 0 , 
								 @PeykTip bigint = 0 , 
								 @OverPay bigint = 0 , 
								 @AmountCash bigint = 0 ,
                                 @TotalCustomerDebt bigint = 0 , 
                                 @TotalCustomerCreditor bigint = 0

			                     AS
			                     IF(@Number_Of_Query = 1) BEGIN SELECT * FROM PeykSettlements WHERE IsHide = 'false' END
			                     ELSE IF(@Number_Of_Query = 2) BEGIN SELECT * FROM PeykSettlements WHERE Id=@Id AND IsHide = 'false' END
			                     ELSE IF(@Number_Of_Query = 3) BEGIN INSERT INTO PeykSettlements (Id,DateCreated,DateModified,IsHide,DateOfHiding,CreatedDataBy,ModifiedDataBy,FirstExtraProperty,SecondExtraProperty,ThirdExtraProperty,FourthExtraProperty,FifthExtraProperty,PeykId,PersianDate,TotalSepidzFactor,TotalPOSMachine,UserId,HaveALunch,AmountFare,AmountOfBuy,Result,TotalNextDayPayment,TotalOnlinePayment,TotalPayMoney,TotalReviceMoney,TotalVariziPayment,AmountOfPersonalityFish,PeykDebtRecive,PeykDebtPayment,PeykTip,OverPay,AmountCash,TotalCustomerDebt,TotalCustomerCreditor)VALUES(@Id,@DateCreated,@DateModified,@IsHide,@DateOfHiding,@CreatedDataBy,@ModifiedDataBy,@FirstExtraProperty,@SecondExtraProperty,@ThirdExtraProperty,@FourthExtraProperty,@FifthExtraProperty,@PeykId,@PersianDate,@TotalSepidzFactor,@TotalPOSMachine,@UserId,@HaveALunch,@AmountFare,@AmountOfBuy,@Result,@TotalNextDayPayment,@TotalOnlinePayment,@TotalPayMoney,@TotalReviceMoney,@TotalVariziPayment,@AmountOfPersonalityFish,@PeykDebtRecive,@PeykDebtPayment,@PeykTip,@OverPay,@AmountCash,@TotalCustomerDebt,@TotalCustomerCreditor) END
			                     ELSE IF(@Number_Of_Query = 4) BEGIN UPDATE PeykSettlements SET  Id=@Id,DateCreated=@DateCreated,DateModified=@DateModified,IsHide=@IsHide,DateOfHiding=@DateOfHiding,CreatedDataBy=@CreatedDataBy,ModifiedDataBy=@ModifiedDataBy,FirstExtraProperty=@FirstExtraProperty,SecondExtraProperty=@SecondExtraProperty,ThirdExtraProperty=@ThirdExtraProperty,FourthExtraProperty=@FourthExtraProperty,FifthExtraProperty=@FifthExtraProperty,PeykId =@PeykId ,PersianDate = @PersianDate,TotalSepidzFactor= @TotalSepidzFactor,TotalPOSMachine=@TotalPOSMachine,UserId=@UserId,HaveALunch=@HaveALunch,AmountFare=@AmountFare,AmountOfBuy=@AmountOfBuy,Result=@Result,TotalNextDayPayment=@TotalNextDayPayment,TotalOnlinePayment=@TotalOnlinePayment,TotalPayMoney=@TotalPayMoney,TotalReviceMoney=@TotalReviceMoney,TotalVariziPayment  =@TotalVariziPayment , AmountOfPersonalityFish = @AmountOfPersonalityFish , PeykDebtRecive = @PeykDebtRecive , PeykDebtPayment = @PeykDebtPayment , PeykTip = @PeykTip , OverPay = @OverPay , AmountCash=@AmountCash , TotalCustomerDebt = @TotalCustomerDebt , TotalCustomerCreditor = @TotalCustomerCreditor WHERE Id=@Id END
			                     ELSE IF(@Number_Of_Query = 5) BEGIN DELETE FROM PeykSettlements WHERE  Id=@Id END
								 ELSE IF(@Number_Of_Query = 6) BEGIN SELECT * FROM PeykSettlements WHERE  PeykId=@PeykId AND CONVERT(date, DateCreated) = @DateCreated END
								 ELSE IF(@Number_Of_Query = 7) BEGIN SELECT * FROM PeykSettlements WHERE  CONVERT(date, DateCreated) = @DateCreated END


			                        ");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}

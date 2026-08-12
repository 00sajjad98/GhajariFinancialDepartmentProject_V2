using Microsoft.EntityFrameworkCore.Migrations;

namespace GhajariFinancialDepartmentProject.Persistence.StoreProcedures.ChashDeskStoreProcedure
{
    public partial class ChashDeskStoreProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.Sql(@"CREATE PROC ChashDeskStoreProcedure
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

			                     @AdadAval bigint=0,
			                     @TotalReciveMoney bigint=0,
			                     @TotalPayMoney bigint=0,
			                     @Difference bigint = 0 ,
								 @AmountCashMoney bigint =0,
								 @Result bigint = 0,
								 @IsFinal bit = false,
								 @PersianDate datetime2(7)=null

								 AS

			                     IF(@Number_Of_Query = 1) BEGIN SELECT * FROM CashDeskCloses WHERE IsHide = 'false' END
			                     ELSE IF(@Number_Of_Query = 2) BEGIN SELECT * FROM CashDeskCloses WHERE Id=@Id AND IsHide = 'false' END
			                     ELSE IF(@Number_Of_Query = 3) BEGIN INSERT INTO CashDeskCloses(Id,DateCreated,DateModified,IsHide,DateOfHiding,CreatedDataBy,ModifiedDataBy,FirstExtraProperty,SecondExtraProperty,ThirdExtraProperty,FourthExtraProperty,FifthExtraProperty,AdadAval,TotalReciveMoney,TotalPayMoney,Difference,AmountCashMoney,Result,IsFinal,PersianDate) VALUES (@Id,@DateCreated,@DateModified,@IsHide,@DateOfHiding,@CreatedDataBy,@ModifiedDataBy,@FirstExtraProperty,@SecondExtraProperty,@ThirdExtraProperty,@FourthExtraProperty,@FifthExtraProperty,@AdadAval,@TotalReciveMoney,@TotalPayMoney,@Difference,@AmountCashMoney,@Result,@IsFinal,@PersianDate) END
			                     ELSE IF(@Number_Of_Query = 4) BEGIN UPDATE CashDeskCloses SET  Id=@Id,DateCreated=@DateCreated,DateModified=@DateModified,IsHide=@IsHide,DateOfHiding=@DateOfHiding,CreatedDataBy=@CreatedDataBy,ModifiedDataBy=@ModifiedDataBy,FirstExtraProperty=@FirstExtraProperty,SecondExtraProperty=@SecondExtraProperty,ThirdExtraProperty=@ThirdExtraProperty,FourthExtraProperty=@FourthExtraProperty,FifthExtraProperty=@FifthExtraProperty,AdadAval=@AdadAval,TotalReciveMoney=@TotalReciveMoney,TotalPayMoney = @TotalPayMoney ,Difference = @Difference ,AmountCashMoney=@AmountCashMoney  ,Result=@Result,IsFinal=@IsFinal,PersianDate=@PersianDate WHERE Id=@Id END
			                     ELSE IF(@Number_Of_Query = 5) BEGIN DELETE FROM CashDeskCloses WHERE  Id=@Id END
								 ELSE IF(@Number_Of_Query = 6) BEGIN SELECT TOP 1 * FROM CashDeskCloses WHERE IsHide = 'false' ORDER BY DateCreated desc END
								 ELSE IF(@Number_Of_Query = 7) BEGIN SELECT TOP 2 * FROM CashDeskCloses WHERE IsHide = 'false' ORDER BY DateCreated desc END

			                        ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }

}

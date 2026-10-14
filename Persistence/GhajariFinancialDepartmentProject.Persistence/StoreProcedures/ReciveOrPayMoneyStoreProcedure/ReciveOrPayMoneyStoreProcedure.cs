using Microsoft.EntityFrameworkCore.Migrations;

namespace GhajariFinancialDepartmentProject.Persistence.StoreProcedures.ReciveOrPayMoneyStoreProcedure
{
    public partial class ReciveOrPayMoneyStoreProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE PROC ReciveOrPayMoneyStoreProcedure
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

			                     @AmountMoney bigint=0,
			                     @Description nvarchar(50)=null,
			                     @PersianDate datetime2(7)=null,
			                     @IsRecive bit=false

			                     AS
			                     IF(@Number_Of_Query = 1) BEGIN SELECT * FROM ReceivceOrPayMonies WHERE IsHide = 'false' END
			                     ELSE IF(@Number_Of_Query = 2) BEGIN SELECT * FROM ReceivceOrPayMonies WHERE Id=@Id AND IsHide = 'false' END
			                     ELSE IF(@Number_Of_Query = 3) BEGIN INSERT INTO ReceivceOrPayMonies (Id,DateCreated,DateModified,IsHide,DateOfHiding,CreatedDataBy,ModifiedDataBy,FirstExtraProperty,SecondExtraProperty,ThirdExtraProperty,FourthExtraProperty,FifthExtraProperty,AmountMoney,Description,PersianDate,IsRecive) VALUES (@Id,@DateCreated,@DateModified,@IsHide,@DateOfHiding,@CreatedDataBy,@ModifiedDataBy,@FirstExtraProperty,@SecondExtraProperty,@ThirdExtraProperty,@FourthExtraProperty,@FifthExtraProperty,@AmountMoney,@Description,@PersianDate,@IsRecive) END
			                     ELSE IF(@Number_Of_Query = 4) BEGIN UPDATE ReceivceOrPayMonies SET  Id=@Id,DateCreated=@DateCreated,DateModified=@DateModified,IsHide=@IsHide,DateOfHiding=@DateOfHiding,CreatedDataBy=@CreatedDataBy,ModifiedDataBy=@ModifiedDataBy,FirstExtraProperty=@FirstExtraProperty,SecondExtraProperty=@SecondExtraProperty,ThirdExtraProperty=@ThirdExtraProperty,FourthExtraProperty=@FourthExtraProperty,FifthExtraProperty=@FifthExtraProperty,AmountMoney=@AmountMoney,Description=@Description,PersianDate = @PersianDate ,IsRecive = @IsRecive  WHERE Id=@Id END
			                     ELSE IF(@Number_Of_Query = 5) BEGIN DELETE FROM ReceivceOrPayMonies WHERE  Id=@Id END
								 ELSE IF(@Number_Of_Query = 6) BEGIN SELECT * FROM ReceivceOrPayMonies WHERE IsHide = 'false' AND IsRecive = 'false' AND CONVERT(date, DateCreated) = @DateCreated  END
								 ELSE IF(@Number_Of_Query = 7) BEGIN SELECT * FROM ReceivceOrPayMonies WHERE IsHide = 'false' AND IsRecive = 'true' AND CONVERT(date, DateCreated) = @DateCreated  END
		                           ELSE IF(@Number_Of_Query = 8) BEGIN SELECT * FROM ReceivceOrPayMonies WHERE IsHide = 'false' AND IsRecive = 'false' AND CONVERT(date, DateCreated) = @DateCreated AND FourthExtraProperty =@FourthExtraProperty  END
                                 ELSE IF(@Number_Of_Query = 9) BEGIN SELECT * FROM ReceivceOrPayMonies WHERE IsHide = 'false' AND IsRecive = 'true' AND CONVERT(date, DateCreated) = @DateCreated AND FourthExtraProperty =@FourthExtraProperty  END

			                        ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}

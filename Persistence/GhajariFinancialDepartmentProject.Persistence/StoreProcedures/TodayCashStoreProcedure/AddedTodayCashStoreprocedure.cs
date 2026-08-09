using Microsoft.EntityFrameworkCore.Migrations;

namespace GhajariFinancialDepartmentProject.Persistence.StoreProcedures.TodayCashStoreProcedure
{
    public partial class AddedTodayCashStoreprocedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE PROC AddedTodayCashStoreprocedure 

                                 @Number_Of_Query smallint,
			                     @Id nvarchar(450)=null ,
                                 @TodayChashMoney BigInt = 0,
                                 @CreatedDate datetime2(7)=null
			                     AS
			                     IF(@Number_Of_Query = 1) BEGIN SELECT * FROM TodayChashes  END
			                     ELSE IF(@Number_Of_Query = 2) BEGIN SELECT * FROM TodayChashes WHERE Id=@Id  END
			                     ELSE IF(@Number_Of_Query = 3) BEGIN INSERT INTO TodayChashes (Id,TodayChashMoney,CreatedDate) VALUES (@Id,@TodayChashMoney,@CreatedDate) END
			                     ELSE IF(@Number_Of_Query = 4) BEGIN UPDATE TodayChashes SET  Id=@Id , TodayChashMoney = @TodayChashMoney , CreatedDate=@CreatedDate WHERE Id=@Id END
			                     ELSE IF(@Number_Of_Query = 5) BEGIN DELETE FROM TodayChashes WHERE  Id=@Id END

			                        ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}

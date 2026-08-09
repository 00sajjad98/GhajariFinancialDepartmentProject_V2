using Microsoft.EntityFrameworkCore.Migrations;

namespace GhajariFinancialDepartmentProject.Persistence.StoreProcedures.AdadAvalStoreProcedure
{
    public partial class AdadAvalStoreProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE PROC AdadAvalStoreProcedure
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
			                     @TotalSalesFromSepidz bigint = 0,
			                     @TotalSalesFromSnappFood bigint = 0,
			                     @TotalSalesFromGhajariWebSite bigint = 0,
			                     @TotalPeykFare bigint = 0,
			                     @TotalSamanBankRecived bigint = 0,
			                     @ReceptionPOS bigint = 0,
			                     @HozoriPOS bigint = 0,
			                     @TotalPeykPOS bigint = 0,
			                     @TotalNotCouned bigint = 0,
			                     @Result bigint = 0,
			                     @FirstPersonalityFactor bigint = 0,
			                     @SecondPersonalityFactor bigint = 0,
			                     @PersianDate datetime2(7)=null

			                     AS
			                     IF(@Number_Of_Query = 1) BEGIN SELECT * FROM AdadAvals WHERE IsHide = 'false' END
			                     ELSE IF(@Number_Of_Query = 2) BEGIN SELECT * FROM AdadAvals WHERE Id=@Id AND IsHide = 'false' END
			                     ELSE IF(@Number_Of_Query = 3) BEGIN INSERT INTO AdadAvals (Id,DateCreated,DateModified,IsHide,DateOfHiding,CreatedDataBy,ModifiedDataBy,FirstExtraProperty,SecondExtraProperty,ThirdExtraProperty,FourthExtraProperty,FifthExtraProperty,TotalSalesFromSepidz,TotalSalesFromSnappFood,TotalSalesFromGhajariWebSite,TotalPeykFare,TotalSamanBankRecived,ReceptionPOS,HozoriPOS,TotalPeykPOS,TotalNotCouned,Result,PersianDate,FirstPersonalityFactor,SecondPersonalityFactor) VALUES (@Id,@DateCreated,@DateModified,@IsHide,@DateOfHiding,@CreatedDataBy,@ModifiedDataBy,@FirstExtraProperty,@SecondExtraProperty,@ThirdExtraProperty,@FourthExtraProperty,@FifthExtraProperty,@TotalSalesFromSepidz,@TotalSalesFromSnappFood,@TotalSalesFromGhajariWebSite,@TotalPeykFare,@TotalSamanBankRecived,@ReceptionPOS,@HozoriPOS,@TotalPeykPOS,@TotalNotCouned,@Result,@PersianDate,FirstPersonalityFactor,SecondPersonalityFactor) END
			                        ELSE IF(@Number_Of_Query = 4) BEGIN UPDATE AdadAvals SET  Id=@Id,DateCreated=@DateCreated,DateModified=@DateModified,IsHide=@IsHide,DateOfHiding=@DateOfHiding,CreatedDataBy=@CreatedDataBy,ModifiedDataBy=@ModifiedDataBy,FirstExtraProperty=@FirstExtraProperty,SecondExtraProperty=@SecondExtraProperty,ThirdExtraProperty=@ThirdExtraProperty,FourthExtraProperty=@FourthExtraProperty,FifthExtraProperty=@FifthExtraProperty,TotalSalesFromSepidz=@TotalSalesFromSepidz,TotalSalesFromSnappFood=@TotalSalesFromSnappFood,TotalSalesFromGhajariWebSite=@TotalSalesFromGhajariWebSite,TotalPeykFare=@TotalPeykFare,TotalSamanBankRecived=@TotalSamanBankRecived,ReceptionPOS=@ReceptionPOS,HozoriPOS=@HozoriPOS,TotalPeykPOS=@TotalPeykPOS,TotalNotCouned=@TotalNotCouned,Result=@Result,PersianDate=@PersianDate , FirstPersonalityFactor=@FirstPersonalityFactor , SecondPersonalityFactor = @SecondPersonalityFactor  WHERE Id=@Id END
			                     ELSE IF(@Number_Of_Query = 5) BEGIN DELETE FROM AdadAvals WHERE  Id=@Id END
			                     ELSE IF(@Number_Of_Query = 6) BEGIN SELECT * FROM AdadAvals WHERE IsHide = 'false' AND CONVERT(date, DateCreated) = @DateCreated  END

			                        ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}

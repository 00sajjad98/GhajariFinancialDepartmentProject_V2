using GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure;

namespace GhajariFinancialDepartmentProject.Infrastructure.Services.PhoneNumberServices
{
    public class PhoneNumberService : IPhoneNumberService
    {
        public bool IsPhoneNumber(string phoneNumber)
        {
            return phoneNumber[0] == '0' && phoneNumber[1] == '9' && phoneNumber.Length == 11 &&
                   IsDigitPhoneNumber(phoneNumber);
        }

        #region Utilities

        private bool IsDigitPhoneNumber(string phonenumber)
        {
            foreach (char c in phonenumber)
            {
                if (c < '0' || c > '9')
                {
                    return false;
                }
            }

            return true;
        }

        #endregion
    }
}

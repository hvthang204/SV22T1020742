using SV22T1020742.DataLayers.Interfaces;
using SV22T1020742.DataLayers.SQLServer;
using SV22T1020742.Models.Security;

namespace SV22T1020742.BusinessLayers
{
    /// <summary>
    /// Cung cấp các chức năng liên quan đến bảo mật và tài khoản người dùng
    /// </summary>
    public static class SecurityDataService
    {
        private static readonly IUserAccountRepository employeeAccountDB;
        private static readonly IUserAccountRepository customerAccountDB;

        static SecurityDataService()
        {
            employeeAccountDB = new EmployeeAccountRepository(Configuration.ConnectionString);
            customerAccountDB = new CustomerAccountRepository(Configuration.ConnectionString);
        }

        /// <summary>
        /// Kiểm tra tài khoản nhân viên (admin)
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        public static async Task<UserAccount?> EmployeeAuthorizeAsync(string userName, string password)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
                return null;

            return await employeeAccountDB.AuthorizeAsync(userName, password);
        }

        /// <summary>
        /// Đổi mật khẩu tài khoản nhân viên
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        public static async Task<bool> ChangeEmployeePasswordAsync(string userName, string password)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
                return false;

            return await employeeAccountDB.ChangePasswordAsync(userName, password);
        }

        /// <summary>
        /// Kiểm tra tài khoản khách hàng
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        public static async Task<UserAccount?> CustomerAuthorizeAsync(string userName, string password)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
                return null;

            return await customerAccountDB.AuthorizeAsync(userName, password);
        }

        /// <summary>
        /// Đổi mật khẩu tài khoản khách hàng
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        public static async Task<bool> ChangeCustomerPasswordAsync(string userName, string password)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
                return false;

            return await customerAccountDB.ChangePasswordAsync(userName, password);
        }
    }
}
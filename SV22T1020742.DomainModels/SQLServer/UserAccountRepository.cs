using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020742.DataLayers.Interfaces;
using SV22T1020742.Models.Security;

namespace SV22T1020742.DataLayers.SQLServer
{
    /// <summary>
    /// Cài đặt các phép xử lý dữ liệu liên quan đến tài khoản sử dụng SQL Server.
    /// Tài khoản nhân viên được lưu trong bảng Employees (Email = UserName).
    /// </summary>
    public class UserAccountRepository : IUserAccountRepository
    {
        private readonly string _connectionString;

        public UserAccountRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<UserAccount?> AuthorizeAsync(string userName, string password)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            string sql = @"
                SELECT CAST(EmployeeID AS nvarchar(20)) AS UserId,
                       Email                            AS UserName,
                       FullName                         AS DisplayName,
                       ISNULL(Email, N'')               AS Email,
                       ISNULL(Photo, N'')               AS Photo,
                       ISNULL(RoleNames, N'')           AS RoleNames
                FROM   Employees
                WHERE  Email      = @UserName
                  AND  Password   = @Password
                  AND  IsWorking  = 1";

            return await connection.QueryFirstOrDefaultAsync<UserAccount>(sql,
                new { UserName = userName, Password = password });
        }

        public async Task<bool> ChangePasswordAsync(string userName, string password)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            string sql = @"
                UPDATE Employees
                SET    Password = @Password
                WHERE  Email    = @UserName";

            int rowsAffected = await connection.ExecuteAsync(sql,
                new { UserName = userName, Password = password });

            return rowsAffected > 0;
        }
    }
}
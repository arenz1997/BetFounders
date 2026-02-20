using BetFounders.Helpers;
using BetFounders.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BetFounders.Services;

public class AuthenticationService : IAuthenticationService
{
    private readonly string _connectionString;

    public AuthenticationService(IConfiguration configuration)
    {
        _connectionString =
            configuration.GetConnectionString("DefaultConnection")!;
    }

    public async Task<LoginResult?> Register(RegisterRequest request)
    {
        PasswordHasher.CreatePasswordHash(
            request.Password,
            out var hash,
            out var salt);

        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var tran = conn.BeginTransaction();

        try
        {
            // Check username
            var checkCmd = new SqlCommand(
                @"SELECT 1 FROM Users WHERE Username = @u",
                conn, tran);

            checkCmd.Parameters.Add("@u", SqlDbType.NVarChar, 20)
                               .Value = request.Username;

            var exists = await checkCmd.ExecuteScalarAsync();
            if (exists != null)
                return null;

            // Insert user
            var insertCmd = new SqlCommand(@"
                INSERT INTO Users (Username, Salt, PasswordHash, CreatedAt)
                OUTPUT INSERTED.ID
                VALUES (@u, @s, @h, GETDATE())",
                conn, tran);

            insertCmd.Parameters.Add("@u", SqlDbType.NVarChar, 20)
                                 .Value = request.Username;
            insertCmd.Parameters.Add("@s", SqlDbType.VarBinary, 64)
                                 .Value = salt;
            insertCmd.Parameters.Add("@h", SqlDbType.VarBinary, 64)
                                 .Value = hash;

            int userId = (int)await insertCmd.ExecuteScalarAsync();

            if (request.ReferralUserId.HasValue)
            {
                var refCmd = new SqlCommand(@"
                    INSERT INTO UserReferals
                    (ReferrerUserID, ReferredUserID, CreatedAt)
                    VALUES (@ref, @new, GETDATE())",
                    conn, tran);

                refCmd.Parameters.Add("@ref", SqlDbType.Int)
                                  .Value = request.ReferralUserId.Value;
                refCmd.Parameters.Add("@new", SqlDbType.Int)
                                  .Value = userId;

                await refCmd.ExecuteNonQueryAsync();
            }

            await tran.CommitAsync();

            return new LoginResult
            {
                Id = userId,
                UserName = request.Username
            };
        }
        catch
        {
            await tran.RollbackAsync();
            throw;
        }
    }

    public async Task<LoginResult?> Login(LoginRequest request)
    {
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        var cmd = new SqlCommand(@"
            SELECT Id, Salt, PasswordHash
            FROM Users
            WHERE Username = @u", conn);

        cmd.Parameters.Add("@u", SqlDbType.NVarChar, 20)
                       .Value = request.Username;

        await using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
            return null;

        var id = reader.GetInt32(0);
        var salt = (byte[])reader["Salt"];
        var hash = (byte[])reader["PasswordHash"];

        var valid = await PasswordHasher.VerifyPassword(
            request.Password, hash, salt);

        return valid
            ? new LoginResult { Id = id, UserName = request.Username }
            : null;
    }
}

using BetFounders.Models;
using BetFounders.ReferralApi.Data;
using Microsoft.Data.SqlClient;

namespace BetFounders.Repositories
{
    public class BetFoundersRepository : IBetFoundersRepository
    {
        private readonly DbConnectionFactory _factory;

        public BetFoundersRepository(DbConnectionFactory factory)
        {
            _factory = factory;
        }

        public async Task<RefSummaryDto> GetSummary(int userId)
        {
            await using var conn = _factory.Create();
            await conn.OpenAsync();

            var cmd = new SqlCommand(@"SELECT COUNT(DISTINCT R.ReferredUserID),
                                              SUM(CASE WHEN ISNULL(B.TotalBet,0) - ISNULL(W.TotalWin,0) > 0
                                                       THEN (ISNULL(B.TotalBet,0) - ISNULL(W.TotalWin,0)) * 0.1
                                                       ELSE 0 END),
                                              SUM(CASE WHEN MONTH(GETDATE()) = MONTH(B.LastBetDate) AND YEAR(GETDATE()) = YEAR(B.LastBetDate)
                                                       THEN (ISNULL(B.TotalBet,0) - ISNULL(W.TotalWin,0)) * 0.1
                                                       ELSE 0 END)
                                       FROM UserReferral R
                                       LEFT JOIN (SELECT UserID, SUM(Amount) TotalBet, MAX(CreationDate) LastBetDate
                                                  FROM Bet GROUP BY UserID) B ON B.UserID = R.ReferredUserID
                                       LEFT JOIN (SELECT UserID, SUM(Amount) TotalWin
                                                  FROM Win GROUP BY UserID) W ON W.UserID = R.ReferredUserID
                                       WHERE R.ReferrerUserID = @userId", conn);

            cmd.Parameters.AddWithValue("@userId", userId);

            await using var reader = await cmd.ExecuteReaderAsync();
            await reader.ReadAsync();

            return new RefSummaryDto
            {
                InvitedUsers = reader.IsDBNull(0) ? 0 : reader.GetInt32(0),
                TotalEarnings = reader.IsDBNull(1) ? 0 : reader.GetDecimal(1),
                CurrentMonthEarnings = reader.IsDBNull(2) ? 0 : reader.GetDecimal(2)
            };
        }

        public List<RefEarningDto> GetByDate(int userId, DateTime from, DateTime to)
        {
            var result = new List<RefEarningDto>();

            using var conn = _factory.Create();
            conn.Open();

            var cmd = new SqlCommand(@"SELECT R.ReferredUserID, SUM(B.Amount), SUM(W.Amount), CASE WHEN SUM(B.Amount) - SUM(W.Amount) > 0
                                              THEN (SUM(B.Amount) - SUM(W.Amount)) * 0.1 ELSE 0 END
                                       FROM UserReferral R
                                       LEFT JOIN Bet B ON B.UserID=R.ReferredUserID AND B.CreationDate BETWEEN @from AND @to
                                       LEFT JOIN Win W ON W.UserID=R.ReferredUserID AND W.CreationDate BETWEEN @from AND @to
                                       WHERE R.ReferrerUserID=@userId
                                       GROUP BY R.ReferredUserID", conn);

            cmd.Parameters.AddWithValue("@userId", userId);
            cmd.Parameters.AddWithValue("@from", from);
            cmd.Parameters.AddWithValue("@to", to);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                result.Add(new RefEarningDto
                {
                    ReferredUserId = reader.GetInt32(0),
                    TotalBet = reader.IsDBNull(1) ? 0 : reader.GetDecimal(1),
                    TotalWin = reader.IsDBNull(2) ? 0 : reader.GetDecimal(2),
                    Earnings = reader.GetDecimal(3)
                });
            }

            return result;
        }

        public List<ChartPointDto> GetMonthlyChart(int userId)
            => GetChart(userId, "yyyy-MM");

        public List<ChartPointDto> GetDailyChart(int userId)
            => GetChart(userId, "yyyy-MM-dd");

        private List<ChartPointDto> GetChart(int userId, string format)
        {
            var list = new List<ChartPointDto>();
            using var conn = _factory.Create();
            conn.Open();

            var cmd = new SqlCommand($@"SELECT FORMAT(B.CreationDate,'{format}'), SUM((B.Amount - ISNULL(W.Amount,0)) * 0.1)
                                        FROM UserReferral R
                                        LEFT JOIN Bet B ON B.UserID = R.ReferredUserID
                                        LEFT JOIN Win W ON W.UserID = B.UserID
                                        WHERE R.ReferrerUserID = @userId
                                        GROUP BY FORMAT(B.CreationDate,'{format}')
                                        ORDER BY 1", conn);

            cmd.Parameters.AddWithValue("@userId", userId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new ChartPointDto
                {
                    Label = reader.GetString(0),
                    Earnings = reader.GetDecimal(1)
                });
            }

            return list;
        }
    }
}

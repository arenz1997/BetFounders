using BetFounders.Models;

namespace BetFounders.Repositories
{
    public interface IBetFoundersRepository
    {
        Task<RefSummaryDto> GetSummary(int userId);
        List<RefEarningDto> GetByDate(int userId, DateTime from, DateTime to);
        List<ChartPointDto> GetMonthlyChart(int userId);
        List<ChartPointDto> GetDailyChart(int userId);
    }
}

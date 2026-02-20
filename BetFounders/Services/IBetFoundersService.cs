using BetFounders.Models;

namespace BetFounders.Services
{
    public interface IBetFoundersService
    {
        Task<RefSummaryDto> GetSummary(int userId);
        List<RefEarningDto> GetByDate(int userId, DateTime from, DateTime to);
        List<ChartPointDto> GetMonthlyChart(int userId);
        List<ChartPointDto> GetDailyChart(int userId);
    }
}

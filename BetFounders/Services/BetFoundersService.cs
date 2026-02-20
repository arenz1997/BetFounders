using BetFounders.Models;
using BetFounders.Repositories;

namespace BetFounders.Services
{
    public class BetFoundersService: IBetFoundersService
    {
        private readonly IBetFoundersRepository _repo;

        public BetFoundersService(IBetFoundersRepository repo)
        {
            _repo = repo;
        }

        public async Task<RefSummaryDto> GetSummary(int userId)
            => await _repo.GetSummary(userId);

        public List<RefEarningDto> GetByDate(int userId, DateTime from, DateTime to)
            => _repo.GetByDate(userId, from, to);

        public List<ChartPointDto> GetMonthlyChart(int userId)
            => _repo.GetMonthlyChart(userId);

        public List<ChartPointDto> GetDailyChart(int userId)
            => _repo.GetDailyChart(userId);
    }
}

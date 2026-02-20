namespace BetFounders.Models
{
    public class RefEarningDto
    {
        public int ReferredUserId { get; set; }
        public decimal TotalBet { get; set; }
        public decimal TotalWin { get; set; }
        public decimal Earnings { get; set; }
    }
}

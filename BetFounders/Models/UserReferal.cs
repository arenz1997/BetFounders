namespace BetFounders.Models
{
    public class UserReferal
    {
        public int Id { get; set; }
        public int ReferrerUserId { get; set; }
        public int ReferredUserId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

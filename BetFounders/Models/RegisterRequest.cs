namespace BetFounders.Models
{
    public class RegisterRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public int? ReferralUserId { get; set; }
    }

}

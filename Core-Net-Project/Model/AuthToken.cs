namespace Core_Net_Project.Model
{
    public class AuthToken
    {
        public string Token { get; set; } = string.Empty;
        public DateTime Expiration { get; set; }
    }
}
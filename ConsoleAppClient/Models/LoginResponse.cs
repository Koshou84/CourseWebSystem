namespace ConsoleAppClient.Models
{
    public class LoginResponse
    {
        /// <summary>
        /// JWT token
        /// </summary>
        public string Token { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
    }
}

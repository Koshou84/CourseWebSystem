namespace WebApiLearn.Models
{
    public class LoginRequest
    {
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginResponse
    {
        /// <summary>
        /// JWT token
        /// </summary>
        public string Token { get; set; }
        public string Username { get; set; }
    }
}

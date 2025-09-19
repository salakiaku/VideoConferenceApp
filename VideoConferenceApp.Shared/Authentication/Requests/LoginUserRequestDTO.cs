namespace VideoConferenceApp.Shared.Authentication.Requests
{
    public class LoginUserRequestDTO
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}

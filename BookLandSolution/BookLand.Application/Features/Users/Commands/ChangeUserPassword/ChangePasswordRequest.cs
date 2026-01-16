namespace BookLand.Application.Features.Users.Commands
{
    public class ChangePasswordRequest
    {
        public int UserId { get; set; }
        public string CurrentPassword { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
        public string ConfirmedNewPassword { get; set; } = string.Empty;
    }
}

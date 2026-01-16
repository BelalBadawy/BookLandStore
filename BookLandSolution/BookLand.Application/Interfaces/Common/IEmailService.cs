namespace BookLand.Application.Interfaces.Common
{
    public interface IEmailService
    {
        Task<string> SendAsync(SendEmailDto request);
    }
}

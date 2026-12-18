namespace RangoJa.Core.Interfaces.Services;

public interface IRecoveryEmailSender
{
    Task SendAsync(string email, string token);
}

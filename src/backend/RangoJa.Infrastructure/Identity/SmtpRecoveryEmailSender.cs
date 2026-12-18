using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using RangoJa.Core.Interfaces.Services;

namespace RangoJa.Infrastructure.Identity;

public sealed class SmtpRecoveryEmailSender(IConfiguration config) : IRecoveryEmailSender
{
    public async Task SendAsync(string email, string token)
    {
        var host = config["Smtp:Host"] ?? throw new InvalidOperationException("SMTP não configurado.");
        var from = config["Smtp:From"] ?? throw new InvalidOperationException("Remetente SMTP não configurado.");
        using var client = new SmtpClient(host, config.GetValue("Smtp:Port", 587))
        {
            EnableSsl = config.GetValue("Smtp:EnableSsl", true)
        };
        var username = config["Smtp:Username"];
        if (!string.IsNullOrWhiteSpace(username))
        {
            client.Credentials = new NetworkCredential(username, config["Smtp:Password"]);
        }

        using var message = new MailMessage(
            from,
            email,
            "RangoJá - recuperação de senha",
            $"Token de recuperação: {token}\nO token expira em 30 minutos e pode ser usado uma vez.");
        await client.SendMailAsync(message);
    }
}

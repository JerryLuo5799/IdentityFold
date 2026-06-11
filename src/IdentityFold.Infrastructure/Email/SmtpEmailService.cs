using System.Net;
using System.Net.Mail;
using IdentityFold.Core.Interfaces.Services;
using Microsoft.Extensions.Configuration;

namespace IdentityFold.Infrastructure.Email;

public class SmtpEmailService : IEmailService
{
    private readonly string _host;
    private readonly int _port;
    private readonly string _from;
    private readonly string? _username;
    private readonly string? _password;
    private readonly bool _enableSsl;

    public SmtpEmailService(IConfiguration configuration)
    {
        _host = configuration["Smtp:Host"] ?? "localhost";
        _port = int.TryParse(configuration["Smtp:Port"], out var p) ? p : 25;
        _from = configuration["Smtp:From"] ?? "noreply@identityfold.local";
        _username = configuration["Smtp:Username"];
        _password = configuration["Smtp:Password"];
        _enableSsl = bool.TryParse(configuration["Smtp:EnableSsl"], out var ssl) && ssl;
    }

    public async Task SendAsync(string to, string subject, string body)
    {
        using var client = new SmtpClient(_host, _port);
        client.EnableSsl = _enableSsl;
        if (!string.IsNullOrEmpty(_username))
            client.Credentials = new NetworkCredential(_username, _password);

        var message = new MailMessage(_from, to, subject, body)
        {
            IsBodyHtml = true
        };
        await client.SendMailAsync(message);
    }
}

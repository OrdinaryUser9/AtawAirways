using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Abstractions.Services;

public interface IEmailService
{
    Task SendEmail(string toEmail, string subject, string body, CancellationToken cancellationToken = default);
}

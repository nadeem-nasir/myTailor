using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyTailor.Web
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string email, string subject, string message);
        Task<bool> SendResetPasswordEmail(string toEmail, string fullName, string callBackUrl);     
        Task<bool> SendWelcomeEmail(string toEmail, string fullName);
        
    }
}

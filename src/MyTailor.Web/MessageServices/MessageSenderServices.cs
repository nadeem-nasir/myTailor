using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;
using MyTailor.Core.AppSettings;
using SendGrid;
using SendGrid.Helpers.Mail;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MyTailor.Web
{
    // This class is used by the application to send Email and SMS
    // when you turn on two-factor authentication in ASP.NET Identity.
    // For more details see this link https://go.microsoft.com/fwlink/?LinkID=532713
    public class MessageSenderServices : IEmailSender
    {
        private readonly IOptions<AppSettings> _appSettings;
        private IHostingEnvironment _env;
        public MessageSenderServices(IOptions<AppSettings> appSettings, IHostingEnvironment env)
        {
            _appSettings = appSettings;
            _env = env;
        }

       
        public Task SendEmailAsync(string email, string subject, string message)
        {
            // Plug in your email service here to send an email.
            return Task.FromResult(0);
        }

        public async Task<bool> SendResetPasswordEmail(string toEmail, string fullName, string callBackUrl)
        {
            try
            {
                var _emailSettings = _appSettings.Value.EmailSettings;
                var sendGridSetting = _appSettings.Value.SendGridSettings;
                var apiKey = sendGridSetting.SendGridApiKey;
                var client = new SendGridClient(apiKey);
                var subject = "Forgot Password ";
                var from = new EmailAddress(_emailSettings.FromEmail, "Meradarzi Support");
                var to = new EmailAddress(toEmail);
                //var pathToFile = $"{_env.ContentRootPath}/Views/Email/Index.cshtml";
                var pathToFile = $"{Directory.GetCurrentDirectory()}/wwwroot/Templates/EmailTemplate/ResetPassword.html";
                var builder = new StringBuilder();
                using (StreamReader SourceReader = System.IO.File.OpenText(pathToFile))
                {
                    builder.Append(SourceReader.ReadToEnd());
                }
                builder.Replace("{{0}}", fullName);
                builder.Replace("{{1}}", callBackUrl);
                var plainTextContent = Regex.Replace(builder.ToString(), "<[^>]*>", "");
                var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, builder.ToString());
                var response = await client.SendEmailAsync(msg);
                if (response.StatusCode == HttpStatusCode.Accepted)
                {
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<bool> SendWelcomeEmail(string toEmail, string fullName)
        {
            try
            {
                var _emailSettings = _appSettings.Value.EmailSettings;
                var sendGridSetting = _appSettings.Value.SendGridSettings;
                var apiKey = sendGridSetting.SendGridApiKey;
                var client = new SendGridClient(apiKey);
                var subject = "Welcome Meradarzi !";
                var from = new EmailAddress(_emailSettings.FromEmail, "Meradarzi Support");
                var to = new EmailAddress(toEmail);

                //var pathToFile = $"{_env.ContentRootPath}/Views/Email/Index.cshtml";
                var pathToFile = $"{Directory.GetCurrentDirectory()}/wwwroot/Templates/EmailTemplate/welcome.html";
                var builder = new StringBuilder();
                using (StreamReader SourceReader = System.IO.File.OpenText(pathToFile))
                {
                    builder.Append(SourceReader.ReadToEnd());
                }
                builder.Replace("{{0}}", fullName);

                var plainTextContent = Regex.Replace(builder.ToString(), "<[^>]*>", "");
                var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, builder.ToString());

                //var pathToFileAttachment = $"{Directory.GetCurrentDirectory()}/wwwroot/Templates/doc/CauselistUser.pdf";

                //var bytes = File.ReadAllBytes(pathToFileAttachment);
                //var file = Convert.ToBase64String(bytes);


                //msg.AddAttachment("CauselistUser.pdf", file);
                var response = await client.SendEmailAsync(msg);
                if (response.StatusCode == HttpStatusCode.Accepted)
                {
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }
        #region private method 
        #endregion
    }
}

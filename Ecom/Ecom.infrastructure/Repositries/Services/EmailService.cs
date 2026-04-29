using Ecom.core.DTO;
using Ecom.core.Services;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.infrastructure.Repositries.Services
{
    public class EmailService : IEmailService
    {
        //smtp (simple mail transfer protocol)
        private readonly IConfiguration configuration;
        public EmailService(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public async Task SendEmail(EmailDTO emailDTO)
        {
            var emailSection = configuration.GetSection("EmailSetting");

            MimeMessage message = new MimeMessage();

            message.From.Add(new MailboxAddress(
                "My Ecom",
                configuration["EmailSetting:From"]
                ));

            //message.To.Add(MailboxAddress.Parse(emailDTO.To));

            message.Subject = emailDTO.Subject;

            message.To.Add(new MailboxAddress(emailDTO.To, emailDTO.To));

            message.Body = new TextPart(MimeKit.Text.TextFormat.Html)
            {
                Text = emailDTO.Content
            };

            //using (var smtp = new MailKit.Net.Smtp.SmtpClient())
            //{
            //    try
            //    {
            //        await smtp.ConnectAsync(configuration["EmailSetting:Smtp"],
            //           int.Parse(configuration["EmailSetting:Port"]), true);
            //        await smtp.AuthenticateAsync(configuration["EmailSetting:Username"],
            //             configuration["EmailSetting:Password"]
            //            );
            //        await smtp.SendAsync(message);
            //    }
            //    catch (Exception ex)
            //    {

            //        throw;
            //    }
            //    finally
            //    {
            //        smtp.Disconnect(true);
            //        smtp.Dispose();

            //    }
            //}

            using var smtp = new SmtpClient();
            try
            {
                await smtp.ConnectAsync(
                    emailSection["Smtp"],
                    int.Parse(emailSection["Port"])
                    //,SecureSocketOptions.StartTls
                );

                await smtp.AuthenticateAsync(
                    emailSection["Username"],
                    emailSection["Password"]
                );

                await smtp.SendAsync(message);

                await smtp.DisconnectAsync(true);
            }
            catch (Exception ex)
            {

                throw;
            }
            finally
            {
                smtp.Disconnect(true);
                smtp.Dispose();

            }
        }
    }
}

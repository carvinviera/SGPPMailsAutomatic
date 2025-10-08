namespace Helper
{
    using MailKit.Net.Smtp;
    using MailsAutomatic;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using MimeKit;
    using System.Threading.Tasks;

    public class MailHelper 
    {
        private readonly IConfiguration configuration;
        private readonly SGPPDataContext context;
        public MailHelper(IConfiguration configuration, SGPPDataContext context)
        {
            this.configuration = configuration;
            this.context = context;
        }

        public bool SendMail(string to, string subject, string body)
        {
            try
            {
                var from = this.configuration["Mail:From"];
                var smtp = this.configuration["Mail:Smtp"];
                var port = this.configuration["Mail:Port"];
                var password = this.configuration["Mail:Password"];

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(from));
                message.To.Add(new MailboxAddress(to));
                message.Subject = subject;
                var bodyBuilder = new BodyBuilder();
                bodyBuilder.HtmlBody = body;
                message.Body = bodyBuilder.ToMessageBody();

                using (var client = new SmtpClient())
                {
                    client.Connect(smtp, int.Parse(port), false);
                    client.Authenticate(from, password);
                    client.Send(message);
                    client.Disconnect(true);
                }

                return true;

            } catch (DbUpdateConcurrencyException) {
                return false;
            }
        }
        public async Task UpdateMailEnvioAsync(mailEnvio item)
        {
            context.Set<mailEnvio>().Update(item);
            await context.SaveChangesAsync();
        }
    }
}



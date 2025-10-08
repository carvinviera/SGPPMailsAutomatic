namespace Data
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using Helper;
    using MailsAutomatic;
    using Microsoft.Extensions.Configuration;

    public class SeedDB
    {
        private readonly IConfiguration configuration;
        private readonly SGPPDataContext context;
        private readonly mailEnviosRepository mailEnvioRepository;
        private readonly MailHelper MailHelper;

        public SeedDB(IConfiguration configuration,SGPPDataContext context, mailEnviosRepository mailEnvioRepository, MailHelper MailHelper)
        {
            this.configuration = configuration;
            this.context = context;
            this.mailEnvioRepository = mailEnvioRepository;
            this.MailHelper = MailHelper;
        }

        public async Task SeedDBAsync()
        {
            var mails = this.mailEnvioRepository.GetMailsAenviar(); 

            if (mails.Count() > 0)
            {
                foreach(var item in mails)
                {
                    bool resultMail = this.MailHelper.SendMail(item.to, item.subject, item.body);
                    item.errorDetalle = resultMail == false ? "Error al enviar el mail al Proveedor" : "";
                    int mailEstado_Enviado = 2;
                    item.mailEstadoid = mailEstado_Enviado;
                    item.fechaModificacion = DateTime.Now;
                    await this.MailHelper.UpdateMailEnvioAsync(item);
                }
            }



        }

    }
}

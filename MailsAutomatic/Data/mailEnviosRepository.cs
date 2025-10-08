namespace MailsAutomatic
{
    using Data;
    using System.Collections.Generic;
    using System.Linq;
    using System;

    public class mailEnviosRepository
    {
        
        private readonly SGPPDataContext context;
        public mailEnviosRepository(SGPPDataContext context) /*: base(context)*/
        {
            this.context = context;
        }

        public IEnumerable<mailEnvio> GetMailsAenviar()
        {
            var mails = context.mailEnvios.Where(z => z.mailEstadoid == 1 && z.estado == true).ToList();
            string fechaHoy = DateTime.Now.ToShortDateString();

            return mails.Where(z => z.fechaEnvio.ToShortDateString() == fechaHoy).ToList();
        }
    }
}



namespace MailsAutomatic
{
    using Data;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;

    public class SGPPDataContext : DbContext
    {
        public DbSet<mailEnvio> mailEnvios { get; set; }

        public SGPPDataContext(DbContextOptions<SGPPDataContext> options) : base(options)  //como es en web
        {
        }
    }

}

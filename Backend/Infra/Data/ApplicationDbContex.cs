using BaseApi.Infra.Data.EntityConfigurations;
using MeuDicionarioNovo.Infra.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace BaseApi.Infra.Data
{
    public class ApplicationDbContex : DbContext
    {
       private IConfiguration _configuration;

        public ApplicationDbContex(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public DbSet<Word> Words { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var dbString = _configuration.GetConnectionString("DefaultConnection");

            optionsBuilder.UseSqlServer(dbString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new WordConfiguration());
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Conventions.Remove(typeof(ForeignKeyIndexConvention));
        }
    }
}

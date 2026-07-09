using MeuDicionarioNovo.Infra.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BaseApi.Infra.Data.EntityConfigurations
{
    public class WordConfiguration : IEntityTypeConfiguration<Word>
    {
        public void Configure(EntityTypeBuilder<Word> builder)
        {
            builder.HasKey(w => w.Id);

            builder.Property(w => w.Base)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(w => w.Definition)
                .HasMaxLength(1000);

            builder.Property(w => w.Tags)
                .HasConversion(
                    v => string.Join(",", v), 
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries) 
                );
        }
    }
}

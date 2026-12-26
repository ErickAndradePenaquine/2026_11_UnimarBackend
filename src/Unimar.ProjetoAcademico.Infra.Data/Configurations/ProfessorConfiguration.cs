using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Unimar.ProjetoAcademico.Domain.Entities;

namespace Unimar.ProjetoAcademico.Infra.Data.Configurations
{
    public class ProfessorConfiguration : IEntityTypeConfiguration<Professor>
    {
        public void Configure(EntityTypeBuilder<Professor> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Nome)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(p => p.Email)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(p => p.Titulacao)
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(p => p.AreaAtuacao)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(p => p.DataCadastro)
                .IsRequired();

            builder.ToTable("TB_Professor");
        }
    }
}

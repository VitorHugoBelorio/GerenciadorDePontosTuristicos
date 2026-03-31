using GerenciadorDePontosTuristicos.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GerenciadorDePontosTuristicos.Data.Configurations
{
    public class PontoTuristicoConfiguration : IEntityTypeConfiguration<PontoTuristico>
    {
        public void Configure(EntityTypeBuilder<PontoTuristico> builder)
        {
            builder.ToTable("PontosTuristicos");

            builder.HasKey(pontoTuristico => pontoTuristico.Id);

            builder.Property(pontoTuristico => pontoTuristico.Nome)
                .HasMaxLength(120)
                .IsRequired();

            builder.Property(pontoTuristico => pontoTuristico.Descricao)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(pontoTuristico => pontoTuristico.Cidade)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(pontoTuristico => pontoTuristico.Estado)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(pontoTuristico => pontoTuristico.Endereco)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(pontoTuristico => pontoTuristico.DataInclusao)
                .IsRequired();

            builder.HasIndex(pontoTuristico => pontoTuristico.DataInclusao);
        }
    }
}

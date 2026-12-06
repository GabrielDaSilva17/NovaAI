using Microsoft.EntityFrameworkCore;
using NovaAI.Models;

namespace NovaAI.Data;

public class NovaAiDbContext : DbContext
{
    public NovaAiDbContext(
        DbContextOptions<NovaAiDbContext> options)
        : base(options)
    {
    }

    public DbSet<ChatConversa> Conversas =>
        Set<ChatConversa>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ChatConversa>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.Property(c => c.Titulo)
                .HasMaxLength(200);

            entity.HasMany(c => c.Mensagens)
                .WithOne()
                .HasForeignKey("ConversaId")
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(c => c.AtualizadaEm);
        });

        modelBuilder.Entity<ChatMensagem>(entity =>
        {
            entity.HasKey(m => m.Id);

            entity.Property(m => m.Conteudo)
                .IsRequired();

            entity.Property(m => m.Papel)
                .HasConversion<string>();
        });
    }
}
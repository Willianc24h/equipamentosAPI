using Microsoft.EntityFrameworkCore;
using EquipamentosApi.Entities;
using BCrypt.Net;

namespace EquipamentosApi.Data {
	public class AppDbContext : DbContext {
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

		public DbSet<Equipamento> Equipamentos { get; set; }
		public DbSet<Historico> Historicos { get; set; }
		public DbSet<Usuario> Usuarios { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder) {
			// Índice único para Tag
			modelBuilder.Entity<Equipamento>()
				.HasIndex(e => e.Tag)
				.IsUnique();

			// Seed de usuário admin
			modelBuilder.Entity<Usuario>().HasData(
                new Usuario
                {
                    Id = Guid.NewGuid(),
                    Nome = "Tecnologia",
                    Email = "tecnologia@central24horas.com.br",
                    SenhaHash = BCrypt.Net.BCrypt.HashPassword("Ss70945358."),
                    DataCriacao = new DateTime(2026, 5, 28)
                }
            );

            base.OnModelCreating(modelBuilder);
		}
	}
}
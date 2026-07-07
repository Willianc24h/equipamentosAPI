using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EquipamentosApi.Entities {
    public class Equipamento {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required, MaxLength(50)]
        public string Tag { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Tipo { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Setor { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Usuario { get; set; }

        [MaxLength(100)]
        public string? Modelo { get; set; }

        [MaxLength(50)]
        public string? Geracao { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal ValorAluguel { get; set; }

        public bool Ativo { get; set; } = true;

        public DateTime DataChegada { get; set; } = DateTime.Now;

        public DateTime? DataSaida { get; set; }

        // Navigation property
        public virtual ICollection<Historico> Historicos { get; set; } = new List<Historico>();
    }
}
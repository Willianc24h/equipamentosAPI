using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace EquipamentosApi.Entities {
    public class Historico {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid EquipamentoId { get; set; }
        public DateTime Data { get; set; } = DateTime.Now;

        [Required, MaxLength(20)]
        public string Acao { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Usuario { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Setor { get; set; } = string.Empty;

        public string? DadosAntigos { get; set; }
        public string? DadosNovos { get; set; }

        [ForeignKey("EquipamentoId")]
        public virtual Equipamento Equipamento { get; set; } = null!;
    }
}
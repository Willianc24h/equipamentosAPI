using System.ComponentModel.DataAnnotations;
using EquipamentosApi.Entities;

namespace EquipamentosApi.DTOs {
    public class EquipamentoDto {
        public Guid Id { get; set; }
        public string Tag { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string Setor { get; set; } = string.Empty;
        public string? Usuario { get; set; }
        public string? Modelo { get; set; }
        public string? Geracao { get; set; }
        public decimal ValorAluguel { get; set; }
        public bool Ativo { get; set; }
        public DateTime DataChegada { get; set; }
        public DateTime? DataSaida { get; set; }
    }

    public class CreateEquipamentoDto {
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

        [Range(0, 999999.99)]
        public decimal ValorAluguel { get; set; } = 0;

        public bool Ativo { get; set; } = true;

        public DateTime DataChegada { get; set; }

        public DateTime? DataSaida { get; set; }
    }

    public class UpdateEquipamentoDto : CreateEquipamentoDto { }
}
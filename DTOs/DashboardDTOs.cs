namespace EquipamentosApi.DTOs {
    public class DashboardDto {
        public int TotalEquipamentos { get; set; }
        public int TotalAtivos { get; set; }
        public decimal ValorTotal { get; set; }
        public List<SetorEstatisticaDto> PorSetor { get; set; } = new();
        public List<TipoEstatisticaDto> PorTipo { get; set; } = new();
    }

    public class SetorEstatisticaDto {
        public string Setor { get; set; } = string.Empty;
        public int Quantidade { get; set; }
        public decimal ValorTotal { get; set; }
    }

    public class TipoEstatisticaDto {
        public string Tipo { get; set; } = string.Empty;
        public int Quantidade { get; set; }
        public decimal ValorTotal { get; set; }
    }
}
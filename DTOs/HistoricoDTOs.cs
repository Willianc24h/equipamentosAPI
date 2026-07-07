namespace EquipamentosApi.DTOs {
	public class HistoricoDto {
		public Guid Id { get; set; }
		public DateTime Data { get; set; }
		public string Acao { get; set; } = string.Empty;
		public string Usuario { get; set; } = string.Empty;
		public string Setor { get; set; } = string.Empty;
		public string? DadosAntigos { get; set; }
		public string? DadosNovos { get; set; }
	}
}
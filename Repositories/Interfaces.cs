// IEquipamentoRepository.cs
using EquipamentosApi.DTOs;
using EquipamentosApi.Entities;

namespace EquipamentosApi.Repositories.Interfaces {
	public interface IEquipamentoRepository {
		Task<List<EquipamentoDto>> GetAllAsync();
		Task<Equipamento?> GetByIdAsync(Guid id);
		Task<Equipamento?> GetByTagAsync(string tag);
		Task<Equipamento> CreateAsync(Equipamento equipamento);
		Task<Equipamento?> UpdateAsync(Guid id, Equipamento equipamento);
		Task<bool> DeleteAsync(Guid id);
		Task<List<HistoricoDto>> GetHistoricoAsync(Guid equipamentoId);
	}
}



namespace EquipamentosApi.Repositories.Interfaces {
	public interface IHistoricoRepository {
		Task<Historico> CreateAsync(Historico historico);
	}
}



namespace EquipamentosApi.Repositories.Interfaces {
	public interface IUsuarioRepository {
		Task<Usuario?> GetByEmailAsync(string email);
	}
}
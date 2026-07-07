using EquipamentosApi.DTOs;

namespace EquipamentosApi.Services.Interfaces
{
    public interface IEquipamentoService
    {
        Task<List<EquipamentoDto>> GetAllAsync();

        Task<EquipamentoDto?> GetByIdAsync(Guid id);

        Task<EquipamentoDto> CreateAsync(CreateEquipamentoDto dto);

        Task<EquipamentoDto?> UpdateAsync(Guid id, UpdateEquipamentoDto dto);

        Task<bool> DeleteAsync(Guid id);

        Task<List<HistoricoDto>> GetHistoricoAsync(Guid equipamentoId);

        Task ImportarEquipamentosAsync(List<CreateEquipamentoDto> equipamentos);
    }
}

namespace EquipamentosApi.Services.Interfaces {
    public interface IAuthService {
        Task<LoginResponseDto?> LoginAsync(LoginDto dto);
    }
}

namespace EquipamentosApi.Services.Interfaces {
    public interface IDashboardService {
        Task<DashboardDto> GetDashboardAsync();
    }
}
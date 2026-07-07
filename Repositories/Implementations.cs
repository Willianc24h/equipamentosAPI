using Microsoft.EntityFrameworkCore;
using EquipamentosApi.Data;
using EquipamentosApi.DTOs;
using EquipamentosApi.Entities;
using EquipamentosApi.Repositories.Interfaces;

namespace EquipamentosApi.Repositories {
    public class EquipamentoRepository : IEquipamentoRepository {
        private readonly AppDbContext _context;

        public EquipamentoRepository(AppDbContext context) {
            _context = context;
        }

        public async Task<List<EquipamentoDto>> GetAllAsync() {
            return await _context.Equipamentos
                .Select(e => new EquipamentoDto {
                    Id = e.Id,
                    Tag = e.Tag,
                    Tipo = e.Tipo,
                    Setor = e.Setor,
                    Usuario = e.Usuario,
                    Modelo = e.Modelo,
                    Geracao = e.Geracao,
                    ValorAluguel = e.ValorAluguel,
                    Ativo = e.Ativo,
                    DataChegada = e.DataChegada,
                    DataSaida = e.DataSaida
                })
                .ToListAsync();
        }

        public async Task<Equipamento?> GetByIdAsync(Guid id) {
            return await _context.Equipamentos.FindAsync(id);
        }

        public async Task<Equipamento?> GetByTagAsync(string tag) {
            return await _context.Equipamentos
                .FirstOrDefaultAsync(e => e.Tag == tag);
        }

        public async Task<Equipamento> CreateAsync(Equipamento equipamento) {
            _context.Equipamentos.Add(equipamento);
            await _context.SaveChangesAsync();
            return equipamento;
        }

        public async Task<Equipamento?> UpdateAsync(Guid id, Equipamento equipamento) {
            var existing = await GetByIdAsync(id);
            if (existing == null) return null;

            _context.Entry(existing).CurrentValues.SetValues(equipamento);
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(Guid id) {
            var equipamento = await GetByIdAsync(id);
            if (equipamento == null) return false;

            _context.Equipamentos.Remove(equipamento);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<HistoricoDto>> GetHistoricoAsync(Guid equipamentoId) {
            return await _context.Historicos
                .Where(h => h.EquipamentoId == equipamentoId)
                .OrderByDescending(h => h.Data)
                .Select(h => new HistoricoDto {
                    Id = h.Id,
                    Data = h.Data,
                    Acao = h.Acao,
                    Usuario = h.Usuario,
                    Setor = h.Setor,
                    DadosAntigos = h.DadosAntigos,
                    DadosNovos = h.DadosNovos
                })
                .ToListAsync();
        }
    }
}



namespace EquipamentosApi.Repositories {
    public class HistoricoRepository : IHistoricoRepository {
        private readonly AppDbContext _context;

        public HistoricoRepository(AppDbContext context) {
            _context = context;
        }

        public async Task<Historico> CreateAsync(Historico historico) {
            _context.Historicos.Add(historico);
            await _context.SaveChangesAsync();
            return historico;
        }
    }
}



namespace EquipamentosApi.Repositories {
    public class UsuarioRepository : IUsuarioRepository {
        private readonly AppDbContext _context;

        public UsuarioRepository(AppDbContext context) {
            _context = context;
        }

        public async Task<Usuario?> GetByEmailAsync(string email) {
            return await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}
using AutoMapper;
using AutoMapper.QueryableExtensions;
using EquipamentosApi.Data;
using EquipamentosApi.DTOs;
using EquipamentosApi.Entities;
using EquipamentosApi.Repositories.Interfaces;
using EquipamentosApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

  namespace EquipamentosApi.Services
{
    public class EquipamentoService : IEquipamentoService
    {
        private readonly IEquipamentoRepository _equipamentoRepo;
        private readonly IHistoricoRepository _historicoRepo;
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;

        public EquipamentoService(
            IEquipamentoRepository equipamentoRepo,
            IHistoricoRepository historicoRepo,
            IMapper mapper,
            AppDbContext context)
        {
            _equipamentoRepo = equipamentoRepo;
            _historicoRepo = historicoRepo;
            _mapper = mapper;
            _context = context;
        }

        public async Task<List<EquipamentoDto>> GetAllAsync()
        {
            return await _equipamentoRepo.GetAllAsync();
        }

        public async Task<EquipamentoDto?> GetByIdAsync(Guid id)
        {
            var equipamento = await _equipamentoRepo.GetByIdAsync(id);

            return equipamento != null
                ? _mapper.Map<EquipamentoDto>(equipamento)
                : null;
        }

        public async Task<EquipamentoDto> CreateAsync(CreateEquipamentoDto dto)
        {
            var tagExistente = await _equipamentoRepo.GetByTagAsync(dto.Tag);

            if (tagExistente != null)
                throw new InvalidOperationException("Tag já existe");

            var equipamento = _mapper.Map<Equipamento>(dto);

            var criado = await _equipamentoRepo.CreateAsync(equipamento);

            var historico = new Historico
            {
                EquipamentoId = criado.Id,
                Acao = "Entrada",
                Usuario = dto.Usuario ?? "Sistema",
                Setor = dto.Setor,

                DadosNovos = JsonSerializer.Serialize(new
                {
                    criado.Tag,
                    criado.Tipo,
                    criado.Setor,
                    criado.Usuario,
                    criado.Modelo,
                    criado.Geracao,
                    criado.ValorAluguel,
                    criado.Ativo
                })
            };

            await _historicoRepo.CreateAsync(historico);

            return _mapper.Map<EquipamentoDto>(criado);
        }

        public async Task ImportarEquipamentosAsync(
            List<CreateEquipamentoDto> equipamentos)
        {
            foreach (var dto in equipamentos)
            {
                var equipamento = new Equipamento
                {
                    Id = Guid.NewGuid(),
                    Tag = dto.Tag,
                    Tipo = dto.Tipo,
                    Setor = dto.Setor,
                    Usuario = dto.Usuario,
                    Modelo = dto.Modelo,
                    Geracao = dto.Geracao,
                    ValorAluguel = dto.ValorAluguel,
                    Ativo = dto.Ativo,
                    DataChegada = dto.DataChegada,
                    DataSaida = dto.DataSaida,

                    Historicos = new List<Historico>()
                };

                equipamento.Historicos.Add(new Historico
                {
                    Id = Guid.NewGuid(),
                    EquipamentoId = equipamento.Id,
                    Data = DateTime.Now,
                    Acao = "Entrada",
                    Usuario = equipamento.Usuario,
                    Setor = equipamento.Setor,

                    DadosNovos = JsonSerializer.Serialize(new
                    {
                        equipamento.Tag,
                        equipamento.Tipo,
                        equipamento.Setor,
                        equipamento.Usuario,
                        equipamento.Modelo,
                        equipamento.Geracao,
                        equipamento.ValorAluguel,
                        equipamento.Ativo
                    })
                });

                await _context.Equipamentos.AddAsync(equipamento);
            }

            await _context.SaveChangesAsync();
        }

        public async Task<EquipamentoDto?> UpdateAsync(
            Guid id,
            UpdateEquipamentoDto dto)
        {
            var equipamento = await _equipamentoRepo.GetByIdAsync(id);

            if (equipamento == null)
                return null;

            if (equipamento.Tag != dto.Tag)
            {
                var tagExistente =
                    await _equipamentoRepo.GetByTagAsync(dto.Tag);

                if (tagExistente != null)
                    throw new InvalidOperationException("Tag já existe");
            }

            bool ativoAnterior = equipamento.Ativo;

            var dadosAntigos = JsonSerializer.Serialize(new
            {
                equipamento.Tag,
                equipamento.Tipo,
                Usuario = equipamento.Usuario ?? "Sistema",
                Setor = equipamento.Setor ?? "Não informado",
                equipamento.Modelo,
                equipamento.Geracao,
                equipamento.ValorAluguel,
                equipamento.Ativo
            });

            string acao = "Editado";

            if (ativoAnterior && !dto.Ativo)
            {
                acao = "Saída";
                equipamento.DataSaida = DateTime.Now;
            }
            else if (!ativoAnterior && dto.Ativo)
            {
                acao = "Entrada";
                equipamento.DataChegada = DateTime.Now;
                equipamento.DataSaida = null;
            }

            equipamento = _mapper.Map(dto, equipamento);

            var atualizado =
                await _equipamentoRepo.UpdateAsync(id, equipamento);

            if (atualizado == null)
                return null;

            var historico = new Historico
            {
                EquipamentoId = id,
                Acao = acao,
                Usuario = dto.Usuario ?? "Sistema",
                Setor = dto.Setor,
                DadosAntigos = dadosAntigos,

                DadosNovos = JsonSerializer.Serialize(new
                {
                    atualizado.Tag,
                    atualizado.Tipo,
                    atualizado.Setor,
                    atualizado.Usuario,
                    atualizado.Modelo,
                    atualizado.Geracao,
                    atualizado.ValorAluguel,
                    atualizado.Ativo
                })
            };

            await _historicoRepo.CreateAsync(historico);

            return _mapper.Map<EquipamentoDto>(atualizado);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _equipamentoRepo.DeleteAsync(id);
        }

        public async Task<List<HistoricoDto>> GetHistoricoAsync(
            Guid equipamentoId)
        {
            return await _equipamentoRepo.GetHistoricoAsync(equipamentoId);
        }
    }
}


namespace EquipamentosApi.Services {
    public class AuthService : IAuthService {
        private readonly IUsuarioRepository _usuarioRepo;
        private readonly IConfiguration _config;

        public AuthService(IUsuarioRepository usuarioRepo, IConfiguration config) {
            _usuarioRepo = usuarioRepo;
            _config = config;
        }

        public async Task<LoginResponseDto?> LoginAsync(LoginDto dto) {
            var usuario = await _usuarioRepo.GetByEmailAsync(dto.Email);
            if (usuario == null || !BCrypt.Net.BCrypt.Verify(dto.Senha, usuario.SenhaHash))
                return null;

            var token = GenerateJwtToken(usuario);

            return new LoginResponseDto {
                Token = token,
                Expiracao = DateTime.Now.AddHours(8),
                Nome = usuario.Nome
            };
        }

        private string GenerateJwtToken(Usuario usuario) {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.Nome),
                new Claim(ClaimTypes.Email, usuario.Email)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt_Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt_Issuer"],
                audience: _config["Jwt_Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(8),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

namespace EquipamentosApi.Services {
    public class DashboardService : IDashboardService {
        private readonly AppDbContext _context;

        public DashboardService(AppDbContext context) {
            _context = context;
        }

        public async Task<DashboardDto> GetDashboardAsync() {
            var ativos = await _context.Equipamentos.CountAsync(e => e.Ativo);
            var total = await _context.Equipamentos.CountAsync();
            var valorTotal = await _context.Equipamentos.SumAsync(e => e.ValorAluguel);

            var porSetor = await _context.Equipamentos
                .GroupBy(e => e.Setor)
                .Select(g => new SetorEstatisticaDto {
                    Setor = g.Key,
                    Quantidade = g.Count(),
                    ValorTotal = g.Sum(e => e.ValorAluguel)
                })
                .OrderByDescending(s => s.Quantidade)
                .ToListAsync();

            var porTipo = await _context.Equipamentos
                .GroupBy(e => e.Tipo)
                .Select(g => new TipoEstatisticaDto {
                    Tipo = g.Key,
                    Quantidade = g.Count(),
                    ValorTotal = g.Sum(e => e.ValorAluguel)
                })
                .OrderByDescending(t => t.Quantidade)
                .ToListAsync();

            return new DashboardDto {
                TotalEquipamentos = total,
                TotalAtivos = ativos,
                ValorTotal = valorTotal,
                PorSetor = porSetor,
                PorTipo = porTipo
            };
        }
    }
}
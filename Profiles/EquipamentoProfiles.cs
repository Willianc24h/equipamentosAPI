// Profiles/EquipamentoProfile.cs
using AutoMapper;
using EquipamentosApi.DTOs;
using EquipamentosApi.Entities;

namespace EquipamentosApi.Profiles {
    public class EquipamentoProfiles : Profile {
        public EquipamentoProfiles() {
            CreateMap<Equipamento, EquipamentoDto>();
            CreateMap<CreateEquipamentoDto, Equipamento>();
            CreateMap<UpdateEquipamentoDto, Equipamento>();
        }
    }
}
using AutoMapper;
using PremiumScheduleMicroService.Application.DTO;
using PremiumScheduleMicroService.Domain.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PremiumScheduleMicroService.Application.Mapping
{
    public class Mappers : Profile
    {
        public Mappers()
        {
            CreateMap<PremiumSchedule, PremiumScheduleResponseDTO>();
            CreateMap<PremiumSchedule,CreatePremiumScheduleDTO>().ReverseMap();
            CreateMap<PremiumSchedule, UpdatePremiumScheduleDTO>().ReverseMap();

        }
    }
}

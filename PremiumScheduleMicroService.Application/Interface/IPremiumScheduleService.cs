using PremiumScheduleMicroService.Application.DTO;
using PremiumScheduleMicroService.Application.DTO.Poilcy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PremiumScheduleMicroService.Application.Interface
{
    public interface IPremiumScheduleService
    {
        Task<List<PremiumScheduleResponseDTO>> GenerateAsync(GeneratePremiumScheduleDTO dto);

        Task<PremiumScheduleResponseDTO> CreateAsync(CreatePremiumScheduleDTO dto);

        Task<List<PremiumScheduleResponseDTO>> GetAllAsync();

        Task<PremiumScheduleResponseDTO?> GetByIdAsync(int id);

        Task<List<PremiumScheduleResponseDTO>> GetByPolicyIdAsync(int policyId);

        Task<PremiumScheduleResponseDTO?> UpdateAsync(int id, UpdatePremiumScheduleDTO dto);

        Task<PremiumScheduleResponseDTO> MarkAsPaidAsync(int id, MarkPremiumPaidDTO dto);
    }
}

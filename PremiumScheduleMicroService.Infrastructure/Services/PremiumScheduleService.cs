using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PremiumScheduleMicroService.Application.DTO;
using PremiumScheduleMicroService.Application.DTO.Poilcy;
using PremiumScheduleMicroService.Application.Interface;
using PremiumScheduleMicroService.Domain.Model;
using PremiumScheduleMicroService.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PremiumScheduleMicroService.Infrastructure.Services
{
    public class PremiumScheduleService : IPremiumScheduleService
    {
        private readonly ApplicationDbContext db;
        private readonly IMapper mapper;
        private readonly PolicyClient policyClient;

        public PremiumScheduleService(ApplicationDbContext db, IMapper mapper, PolicyClient policyClient )
        {
            this.db = db;
            this.mapper = mapper;
            this.policyClient = policyClient;
        }

        public async Task<List<PremiumScheduleResponseDTO>> GenerateAsync(GeneratePremiumScheduleDTO dto)
        {
            if (dto.NumberOfInstallments <= 0)
                throw new Exception("Number of installments must be greater than zero");

            var alreadyExists = await db.PremiumSchedules
                .AnyAsync(x => x.PolicyId == dto.PolicyId);

            if (alreadyExists)
                throw new Exception("Premium schedules already generated for this policy");

            var schedules = new List<PremiumSchedule>();

            for (int i = 0; i < dto.NumberOfInstallments; i++)
            {
                schedules.Add(new PremiumSchedule
                {
                    PolicyId = dto.PolicyId,
                    DueDate = dto.StartedDate.ToDateTime(TimeOnly.MinValue).AddMonths(i),
                    Amount = dto.PremiumAmount,
                    IsPaid = false,
                    Status = "Pending",
                    Remarks = $"Installment {i + 1}"
                });
            }

            db.PremiumSchedules.AddRange(schedules);
            await db.SaveChangesAsync();

            return mapper.Map<List<PremiumScheduleResponseDTO>>(schedules);
        }

        public async Task<PremiumScheduleResponseDTO> CreateAsync(CreatePremiumScheduleDTO dto)
        {
            var schedule = mapper.Map<PremiumSchedule>(dto);

            schedule.IsPaid = false;
            schedule.Status = "Pending";

            db.PremiumSchedules.Add(schedule);
            await db.SaveChangesAsync();

            return mapper.Map<PremiumScheduleResponseDTO>(schedule);
        }

        public async Task<List<PremiumScheduleResponseDTO>> GetAllAsync()
        {
            var data = await db.PremiumSchedules
                .OrderByDescending(x => x.PremiumScheduleId)
                .ToListAsync();

            var result = new List<PremiumScheduleResponseDTO>();

            foreach (var schedule in data)
            {
                result.Add(await BuildPaymentResponse(schedule));
            }

            return result;
        }

        public async Task<PremiumScheduleResponseDTO?> GetByIdAsync(int id)
        {
            var schedule = await db.PremiumSchedules.FindAsync(id);

            if (schedule == null)
                return null;

            var response =  mapper.Map<PremiumScheduleResponseDTO>(schedule);

            var policy = await policyClient.GetPolicy(schedule.PolicyId);

            if(policy != null)
            {
               response.PolicyNumber = policy.PolicyNumber;
                response.CustomerName = policy.Customer?.FirstName;
                    response.policyTypeName = policy.policyTypeName;
            }

            return response;
        }

        public async Task<List<PremiumScheduleResponseDTO>> GetByPolicyIdAsync(int policyId)
        {
            var data = await db.PremiumSchedules
                .Where(x => x.PolicyId == policyId)
                .OrderBy(x => x.DueDate)
                .ToListAsync();

            var result  = new  List<PremiumScheduleResponseDTO>();

            foreach( var payment in data)
            {
                result.Add(await BuildPaymentResponse(payment));
            }

            return result;

        }


        private async Task<PremiumScheduleResponseDTO> BuildPaymentResponse(PremiumSchedule schedule)
        {
            var response = mapper.Map<PremiumScheduleResponseDTO>(schedule);

            try
            {
                var policy = await policyClient.GetPolicy(schedule.PolicyId);

                if (policy != null)
                {
                    response.PolicyNumber = policy.PolicyNumber;
                    response.policyTypeName = policy.policyTypeName;
                    response.CustomerName =
                        $"{policy.Customer?.FirstName} ".Trim();
                }
            }
            catch (Exception)
            {
                // DO NOT break API if policy not found
                response.PolicyNumber = "Not Found";
                response.policyTypeName = "N/A";
                response.CustomerName = "N/A";
            }

            return response;
        }

        public async Task<PremiumScheduleResponseDTO?> UpdateAsync(int id, UpdatePremiumScheduleDTO dto)
        {
            var schedule = await db.PremiumSchedules.FindAsync(id);

            if (schedule == null)
                return null;

            if (schedule.IsPaid)
                throw new Exception("Paid premium schedule cannot be updated");

            schedule.DueDate = dto.DueDate;
            schedule.Amount = dto.Amount;
            schedule.Remarks = dto.Remarks;

            await db.SaveChangesAsync();

            return mapper.Map<PremiumScheduleResponseDTO>(schedule);
        }

        public async Task<PremiumScheduleResponseDTO> MarkAsPaidAsync(int id, MarkPremiumPaidDTO dto)
        {
            var schedule = await db.PremiumSchedules.FindAsync(id);

            if (schedule == null)
                throw new Exception("Premium schedule not found");

            if (schedule.IsPaid)
                throw new Exception("Premium schedule already paid");

            schedule.IsPaid = true;
            schedule.Status = "Paid";
            schedule.PaidDate = DateTime.Now;
            schedule.PaymentId = dto.PaymentId;

            await db.SaveChangesAsync();

            return mapper.Map<PremiumScheduleResponseDTO>(schedule);
        }
    }
}

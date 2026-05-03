using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PremiumScheduleMicroService.Application.DTO;
using PremiumScheduleMicroService.Application.DTO.Poilcy;
using PremiumScheduleMicroService.Application.Interface;

namespace PremiumScheduleMicroService.Api.Controllers
{
    [Route("api")]
    [ApiController]
    //[Authorize]
    public class PremiumScheduleController : ControllerBase
    {
      
            private readonly IPremiumScheduleService service;

            public PremiumScheduleController(IPremiumScheduleService service)
            {
                this.service = service;
            }

            private int GetUserId()
            {
                var userId = User.FindFirst("userId")?.Value;

                if (string.IsNullOrEmpty(userId))
                    throw new UnauthorizedAccessException("UserId not found in token");

                return int.Parse(userId);
            }

       

        [HttpPost]
            //[Authorize(Roles = "Admin,Agent")]
            public async Task<IActionResult> Create(CreatePremiumScheduleDTO dto)
            {
                var result = await service.CreateAsync(dto);

                return Ok(ApiResponse<PremiumScheduleResponseDTO>.SuccessResponse(
                    result,
                    "Premium schedule created successfully"
                ));
            }

            [HttpGet]
            //[Authorize(Roles = "Admin,Agent")]
            public async Task<IActionResult> GetAll()
            {
                var result = await service.GetAllAsync();

            return Ok(ApiResponse<object>.SuccessResponse(
                result,
                "Premium schedules fetched successfully"
            ));
            //return Ok(result);
            }

            [HttpGet("{id}")]
            public async Task<IActionResult> GetById(int id)
            {
                var result = await service.GetByIdAsync(id);

                if (result == null)
                    return NotFound(ApiResponse<object>.ErrorResponse("Premium schedule not found"));

                return Ok(ApiResponse<object>.SuccessResponse(
                    result,
                    "Premium schedule fetched successfully"
                ));
            }

            

            

            [HttpGet("policy/{policyId}")]
            //[Authorize(Roles = "Admin,Agent")]
            public async Task<IActionResult> GetByPolicyId(int policyId)
            {
                var result = await service.GetByPolicyIdAsync(policyId);

                return Ok(ApiResponse<object>.SuccessResponse(
                    result,
                    "Policy premium schedules fetched successfully"
                ));
            }

            
            

            [HttpPut("{id}")]
            //[Authorize(Roles = "Admin,Agent")]
            public async Task<IActionResult> Update(int id, UpdatePremiumScheduleDTO dto)
            {
                var result = await service.UpdateAsync(id, dto);

                if (result == null)
                    return NotFound(ApiResponse<object>.ErrorResponse("Premium schedule not found"));

                return Ok(ApiResponse<object>.SuccessResponse(
                    result,
                    "Premium schedule updated successfully"
                ));
            }

            [HttpPut("mark-paid/{id}")]
            //[Authorize(Roles = "Admin,Agent")]
            public async Task<IActionResult> MarkAsPaid(int id, MarkPremiumPaidDTO dto)
            {
                var result = await service.MarkAsPaidAsync(id, dto);

                return Ok(ApiResponse<object>.SuccessResponse(
                    result,
                    "Premium schedule marked as paid successfully"
                ));
            }

        [HttpPost("generate")]
        public async Task<IActionResult> Generate(GeneratePremiumScheduleDTO dto)
        {
            var result = await service.GenerateAsync(dto);

            return Ok(ApiResponse<object>.SuccessResponse(
                result,
                "Premium schedules generated successfully"
            ));
        }
    }
    }

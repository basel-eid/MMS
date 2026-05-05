using Meter_Management_System.Dtos.MeterDTOs;
using Meter_Management_System.Interfaces.MeterInterfaces;
using Meter_Management_System.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Meter_Management_System.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class MeterController : ControllerBase
    {
       private readonly IMeterService _meterService;

        public MeterController(IMeterService meterService)
        {
            _meterService = meterService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] int? status, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            if (User.IsInRole("Admin"))
            {
                var allResult = await _meterService.GetPagedMetersAsync(search, status, pageNumber, pageSize);
                return Ok(allResult);
            }
            var userId = User.FindFirstValue("userId")
                         ?? User.FindFirstValue(ClaimTypes.NameIdentifier)
                         ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "User ID not found in token. Please re-login." });
            }

            var agentResult = await _meterService.GetPagedMetersForAgentAsync(userId, search, pageNumber, pageSize);

            return Ok(agentResult);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var meter = await _meterService.GetMeterByIdAsync(id);

            if (meter == null) return NotFound("Meter not found in database.");

            var userId = User.FindFirstValue("userId") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!User.IsInRole("Admin"))
            {
                
                if (meter.AssignedToUserId != userId)
                {
                    
                    return NotFound("you don't have the permission to see this meter");
                }
            }

            return Ok(meter);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("status/{status}")]
        public async Task<IActionResult> GetByStatus(MeterStatus status)
        {
            var meters = await _meterService.GetMetersByStatusAsync(status);
            return Ok(meters);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("agent/{agentId}")]
        public async Task<IActionResult> GetByAgentId(string agentId)
        {
            var meters = await _meterService.GetMetersByAgentIdAsync(agentId);
            return Ok(meters);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromForm] MeterCreateDTO meterDto)
        {
            
            var result = await _meterService.AddMeterAsync(meterDto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost("bulk-upload")]
        public async Task<IActionResult> BulkUpload([FromBody] BulkMeterUploadDto bulkDto)
        {
            var result = await _meterService.BulkUploadMetersAsync(bulkDto);
            if (!result) return BadRequest("Failed to upload meters. Check your data.");
            return Ok(new { message = "Meters uploaded successfully." });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] MeterUpdateDTO updateDto)
        {
            var userId = User.FindFirstValue("userId") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId)) return Unauthorized();

           
            bool isAdmin = User.IsInRole("Admin");

            var result = await _meterService.UpdateMeterAsync(id, updateDto, userId, isAdmin);

            if (!result)
                return BadRequest("Update failed: Meter not found or you don't have permission.");

            return Ok(new { message = "Updated successfully" });
        }

        [HttpPost("{id}/assign/{agentId}")]
        [Authorize(Roles = "Admin")] 
        public async Task<IActionResult> Assign(int id, string agentId)
        {
           
            var result = await _meterService.AssignMeterToAgentAsync(id, agentId);

            if (!result)
            {
                return BadRequest("Could not assign meter. Make sure the ID and Agent ID are valid.");
            }

            return Ok(new { message = "Meter assigned successfully." });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _meterService.DeleteMeterAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}

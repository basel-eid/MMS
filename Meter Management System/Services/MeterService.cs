using AutoMapper;
using System.Security.Claims;
using Meter_Management_System.Dtos.MeterDTOs;
using Meter_Management_System.Interfaces.MeterInterfaces;
using Meter_Management_System.Models;
using Meter_Management_System.Repositories.IRepos;
using Microsoft.AspNetCore.Identity;
using System.Linq.Expressions;

namespace Meter_Management_System.Services
{
    public class MeterService : IMeterService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<MeterService> _logger;
        public MeterService(IUnitOfWork unitOfWork, IMapper mapper, UserManager<ApplicationUser> userManager, ILogger<MeterService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userManager = userManager;
            _logger = logger;
        }


        public async Task<MeterReadDTO> AddMeterAsync(MeterCreateDTO meter)
        {
            _logger.LogInformation("Creating a new meter with Serial Number: {SerialNumber}", meter.SerialNumber);

            var _meter = new Meter
            {
                SerialNumber = meter.SerialNumber,
                Status = MeterStatus.OnStock,
                CreatedAt = DateTime.Now
            };

            if (meter.ImageFile != null && meter.ImageFile.Length > 0)
            {
                _logger.LogInformation("Uploading image for meter: {SerialNumber}", meter.SerialNumber);
                string wwwRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                string uploadsFolder = Path.Combine(wwwRootPath, "uploads");

                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(meter.ImageFile.FileName);
                string filePath = Path.Combine(uploadsFolder, fileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await meter.ImageFile.CopyToAsync(fileStream);
                }

                _meter.ImageUrl = "uploads/" + fileName;
            }
            else
            {
                _meter.ImageUrl = "uploads/default_meter.jpg";
            }

            await _unitOfWork.Meters.AddAsync(_meter);
            await _unitOfWork.CompleteAsync();

            _logger.LogInformation("Meter {SerialNumber} added successfully with ID {Id}", _meter.SerialNumber, _meter.Id);
            return _mapper.Map<MeterReadDTO>(_meter);
        }

        public async Task<bool> AssignMeterToAgentAsync(int meterId, string agentId)
        {
            _logger.LogInformation("Assigning meter ID {MeterId} to agent ID {AgentId}", meterId, agentId);

            var meter = await _unitOfWork.Meters.GetByIdAsync(meterId);
            if (meter == null)
            {
                _logger.LogWarning("Assignment failed: Meter ID {MeterId} not found", meterId);
                return false;
            }

            var agent = await _userManager.FindByIdAsync(agentId);
            if (agent == null)
            {
                _logger.LogWarning("Assignment failed: Agent ID {AgentId} not found", agentId);
                return false;
            }

            meter.AssignedToUserId = agentId;
            meter.Status = MeterStatus.AssignedToAgent;

            _unitOfWork.Meters.Update(meter);
            var success = await _unitOfWork.CompleteAsync() > 0;

            if (success) _logger.LogInformation("Meter {SerialNumber} successfully assigned to agent {AgentName}", meter.SerialNumber, agent.UserName);

            return success;
        }

        public async Task<bool> BulkUploadMetersAsync(BulkMeterUploadDto meters)
        {
            _logger.LogInformation("Starting bulk upload for {Count} meters", meters.SerialNumbers?.Count() ?? 0);

            if (meters.SerialNumbers == null || !meters.SerialNumbers.Any()) return false;

            var metersList = meters.SerialNumbers.Select(sn => new Meter
            {
                SerialNumber = sn,
                Status = MeterStatus.OnStock,
                CreatedAt = DateTime.Now,
            }).ToList();

            await _unitOfWork.Meters.AddRangeAsyncMeters(metersList);
            var success = await _unitOfWork.CompleteAsync() > 0;

            if (success) _logger.LogInformation("Bulk upload completed successfully");

            return success;
        }

        public async Task<bool> DeleteMeterAsync(int id)
        {
            _logger.LogInformation("Attempting to delete meter ID {Id}", id);

            var meter = await _unitOfWork.Meters.GetByIdAsync(id);
            if (meter == null)
            {
                _logger.LogWarning("Delete failed: Meter ID {Id} not found", id);
                return false;
            }

            _unitOfWork.Meters.Delete(meter);
            var success = await _unitOfWork.CompleteAsync() > 0;

            if (success) _logger.LogInformation("Meter ID {Id} deleted successfully", id);

            return success;
        }

        public async Task<IEnumerable<MeterReadDTO>> GetAllMetersAsync()
        {
            _logger.LogInformation("Fetching all meters from database");
            var meters = await _unitOfWork.Meters.GetAllWithIncludeAsync(m => m.AssignedToUser);
            return _mapper.Map<IEnumerable<MeterReadDTO>>(meters);
        }

        public async Task<MeterReadDTO?> GetMeterByIdAsync(int id)
        {
            _logger.LogInformation("Fetching details for meter ID {Id}", id);
            var meter = await _unitOfWork.Meters.GetByIdWithIncludeAsync(id, m => m.AssignedToUser);
            if (meter == null) _logger.LogWarning("Meter ID {Id} not found", id);
            return _mapper.Map<MeterReadDTO>(meter);
        }

        public async Task<IEnumerable<MeterReadDTO>> GetMetersByAgentIdAsync(string agentId)
        {
            _logger.LogInformation("Fetching meters assigned to agent ID {AgentId}", agentId);
            var allMeters = await _unitOfWork.Meters.GetAllWithIncludeAsync(m => m.AssignedToUser);
            var agentMeters = allMeters.Where(m => m.AssignedToUserId == agentId);
            return _mapper.Map<IEnumerable<MeterReadDTO>>(agentMeters);
        }

        public async Task<IEnumerable<MeterReadDTO>> GetMetersByStatusAsync(MeterStatus status)
        {
            _logger.LogInformation("Fetching meters with status: {Status}", status);
            var allMeters = await _unitOfWork.Meters.GetAllWithIncludeAsync(m => m.AssignedToUser);
            var filteredMeters = allMeters.Where(m => m.Status == status);
            return _mapper.Map<IEnumerable<MeterReadDTO>>(filteredMeters);
        }

        public async Task<PaginatedResult<MeterReadDTO>> GetPagedMetersAsync(string? search, int? status, int pageNumber, int pageSize)
        {
            _logger.LogInformation("Fetching paged meters - Page: {PageNumber}, Size: {PageSize}, Search: {Search}", pageNumber, pageSize, search);

            Expression<Func<Meter, bool>> filter = m =>
                (string.IsNullOrEmpty(search) || m.SerialNumber.Contains(search)) &&
                (!status.HasValue || (int)m.Status == status.Value);

            var (meters, totalCount) = await _unitOfWork.Meters.GetPagedAsync(filter, pageNumber, pageSize, m => m.AssignedToUser);

            return new PaginatedResult<MeterReadDTO>
            {
                Items = _mapper.Map<IEnumerable<MeterReadDTO>>(meters),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };
        }

        public async Task<PaginatedResult<MeterReadDTO>> GetPagedMetersForAgentAsync(string agentId, string? search, int pageNumber, int pageSize)
        {
            _logger.LogInformation("Fetching paged meters for Agent ID {AgentId}", agentId);

            Expression<Func<Meter, bool>> filter = m =>
                m.AssignedToUserId == agentId &&
                (string.IsNullOrEmpty(search) || m.SerialNumber.Contains(search));

            var (meters, totalCount) = await _unitOfWork.Meters.GetPagedAsync(filter, pageNumber, pageSize, m => m.AssignedToUser);

            return new PaginatedResult<MeterReadDTO>
            {
                Items = _mapper.Map<IEnumerable<MeterReadDTO>>(meters),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };
        }

        public async Task<bool> UpdateMeterAsync(int id, MeterUpdateDTO meter, string userId, bool isAdmin)
        {
            _logger.LogInformation("Update request for meter ID {Id} by User {UserId}", id, userId);

            var existingMeter = await _unitOfWork.Meters.GetByIdAsync(id);
            if (existingMeter == null)
            {
                _logger.LogWarning("Update failed: Meter ID {Id} not found", id);
                return false;
            }

            if (!isAdmin && existingMeter.AssignedToUserId != userId)
            {
                _logger.LogWarning("Unauthorized update attempt on meter ID {Id} by User {UserId}", id, userId);
                return false;
            }

            _mapper.Map(meter, existingMeter);

            if (meter.ImageFile != null)
            {
                _logger.LogInformation("Updating image for meter ID {Id}", id);
                if (!string.IsNullOrEmpty(existingMeter.ImageUrl))
                {
                    var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", existingMeter.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
                }

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(meter.ImageFile.FileName)}";
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/meters");

                if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                var fullPath = Path.Combine(folderPath, fileName);
                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await meter.ImageFile.CopyToAsync(stream);
                }

                existingMeter.ImageUrl = "uploads/meters/" + fileName;
            }

            _unitOfWork.Meters.Update(existingMeter);
            var success = await _unitOfWork.CompleteAsync() > 0;

            if (success) _logger.LogInformation("Meter ID {Id} updated successfully", id);

            return success;
        }
    }
}

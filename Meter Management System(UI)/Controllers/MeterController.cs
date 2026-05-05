using Meter_Management_System_UI_.Interfaces;
using Meter_Management_System_UI_.Models.ViewModel;
using Meter_Management_System_UI_.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meter_Management_System_UI_.Controllers
{
    [Route("[controller]/[action]")]
    public class MeterController : Controller
    {
        private readonly IMeterService _meterService;

        public MeterController(IMeterService meterService)
        {
            _meterService = meterService;
        }

        public async Task<IActionResult> Index(string search, int? status, int pageNumber = 1)
        {
            try
            {
                var model = await _meterService.GetMetersAsync(search, status,pageNumber, 10);

                ViewBag.SearchTerm = search;
                ViewBag.CurrentStatus = status;

                return View(model);
            }
            catch (Exception)
            {
                return View(new MeterIndexViewModel());
            }
        }
        public async Task<IActionResult> Details(int id)
        {
            var meter = await _meterService.GetMeterByIdAsync(id);

            if (meter == null)
            {
                return NotFound();
            }

            return View(meter);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View(new MeterCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MeterCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var success = await _meterService.CreateMeterAsync(model);

            if (success)
            {
                TempData["Success"] = "Meter added successfully!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Failed to add meter. Serial number might be duplicate.");
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var meter = await _meterService.GetMeterByIdAsync(id);
            if (meter == null) return NotFound();

            var updateModel = new MeterUpdateViewModel
            {
                Id = meter.Id,
                SerialNumber = meter.SerialNumber,
                ImageUrl = meter.ImageUrl
            };
            return View(updateModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MeterUpdateViewModel model)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            var success = await _meterService.UpdateMeterAsync(id, model);
            if (success) return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Unable to update meter. Please try again.");
            return View(model);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Assign(int id, string agentId) 
        {
            if (!User.IsInRole("Admin"))
            {
                TempData["Error"] = "Unauthorized: You do not have permission to assign meters.";
                return RedirectToAction(nameof(Index));
            }

            if (id <= 0 || string.IsNullOrEmpty(agentId))
            {
                TempData["Error"] = "Invalid Data.";
                return RedirectToAction(nameof(Index));
            }
            var model = new AssignMeterViewModel { MeterId = id, AgentId = agentId };
            var success = await _meterService.AssignMeterToAgentAsync(model);

            if (success)
            {
                TempData["Success"] = "Meter assigned successfully.";
            }
            else
            {
                TempData["Error"] = "Assignment failed. Check meter status or Agent ID.";
            }

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (!User.IsInRole("Admin"))
            {
                TempData["Error"] = "Unauthorized: Only Admins can delete meters.";
                return RedirectToAction(nameof(Details), new { id = id });
            }

            var success = await _meterService.DeleteMeterAsync(id);

            if (success)
            {
                TempData["Success"] = "Meter deleted successfully from the system.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = "An error occurred while deleting the meter. Please try again.";
            return RedirectToAction(nameof(Details), new { id = id });
        }
        [HttpGet] 
        [Authorize(Roles = "Admin")]
        public IActionResult BulkCreate()
        {
            return View(new MeterBulkCreateViewModel());
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BulkCreate(MeterBulkCreateViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

      
            if (model.SerialNumbers == null || !model.SerialNumbers.Any())
            {
                ModelState.AddModelError("", "No serial numbers were detected. Please check the input format.");
                return View(model);
            }

            var success = await _meterService.BulkCreateMetersAsync(model.SerialNumbers);

            if (success)
            {
                TempData["Success"] = "Bulk meters added successfully!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Failed to add meters. Please ensure the serial numbers are unique and match the required format.");
            return View(model);
        }
    }
}

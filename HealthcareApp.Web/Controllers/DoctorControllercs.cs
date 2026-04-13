using HealthcareApp.BLL.DTOs;
using HealthcareApp.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HealthcareApp.Web.Controllers
{
    public class DoctorController : Controller
    {
        private readonly IDoctorService _service;

        public DoctorController(IDoctorService service)
        {
            _service = service;
        }

        // ================= SPECIALIZATION DROPDOWN =================
        private List<SelectListItem> GetSpecializations()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Value="Cardiology", Text="Cardiology" },
                new SelectListItem { Value="Neurology", Text="Neurology" },
                new SelectListItem { Value="Orthopedics", Text="Orthopedics" },
                new SelectListItem { Value="Pediatrics", Text="Pediatrics" }
            };
        }

        // ================= INDEX =================
        public async Task<IActionResult> Index(string? search)
        {
            var doctors = await _service.GetAllDoctorsAsync();

            if (!string.IsNullOrEmpty(search))
            {
                doctors = doctors.Where(d =>
                    d.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    d.Specialization.Contains(search, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }

            return View(doctors);
        }

        // ================= CREATE GET =================
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Specializations = GetSpecializations();
            return View();
        }

        // ================= CREATE POST =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DoctorDto doctor)
        {
            try
            {
                await _service.AddDoctorAsync(doctor);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Specializations = GetSpecializations();
                ModelState.AddModelError("", ex.Message);
                return View(doctor);
            }
        }

        // ================= EDIT GET =================
        public async Task<IActionResult> Edit(int id)
        {
            var doctor = await _service.GetDoctorByIdAsync(id);

            if (doctor == null)
                return NotFound();

            ViewBag.Specializations = GetSpecializations();
            return View(doctor);
        }

        // ================= EDIT POST =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(DoctorDto doctor)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ViewBag.Specializations = GetSpecializations();
                    return View(doctor);
                }

                await _service.UpdateDoctorAsync(doctor);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Specializations = GetSpecializations();
                ModelState.AddModelError("", ex.Message);
                return View(doctor);
            }
        }
        //Details of Doctors
        public async Task<IActionResult> Details(int id)
        {
            var doctor = await _service.GetDoctorByIdAsync(id);

            if (doctor == null)
                return NotFound();

            return View(doctor);
        }
        //  DELETE Doctor 
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteDoctorAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
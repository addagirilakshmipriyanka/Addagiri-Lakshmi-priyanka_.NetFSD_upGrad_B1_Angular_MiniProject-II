using HealthcareApp.BLL.DTOs;
using HealthcareApp.BLL.Interfaces;
using HealthcareApp.BLL.Validation;
using HealthcareApp.Entities;
using HealthcareApp.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace HealthcareApp.Web.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly IAppointmentService _service;
        private readonly IPatientService _patientService;
        private readonly IDoctorService _doctorService;
        private readonly AppointmentValidator _validator;

        public AppointmentController(
            IAppointmentService service,
            IPatientService patientService,
            IDoctorService doctorService,
            AppointmentValidator validator)
        {
            _service = service;
            _patientService = patientService;
            _doctorService = doctorService;
            _validator = validator;
        }

        //  INDEX + SEARCH
        public async Task<IActionResult> Index(DateTime? date, string status)
        {
            var model = new AppointmentViewModel();

            var data = await _service.GetAllAsync();
            // DATE FILTER 
            if (date.HasValue)
            {
                data = data.Where(a =>
                    a.Date.HasValue &&
                    a.Date.Value.Date == date.Value.Date
                ).ToList();
            }

            // STATUS FILTER 
            if (!string.IsNullOrWhiteSpace(status))
            {
                data = data.Where(a =>
                    a.Status.ToString().Equals(status, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }

            model.Appointments = data;

            await LoadDropdowns(model);

            model.FilterDate = date;
            model.FilterStatus = status;

            return View(model);
        }
        public async Task<IActionResult> Create()
        {
            var model = new AppointmentViewModel();
            await LoadDropdowns(model);
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Create(AppointmentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdowns(model);
                return View(model);
            }

            var dto = model.Appointment;

            var errors = await _validator.ValidateAsync(dto);

            if (errors.Any())
            {
                foreach (var e in errors)
                    ModelState.AddModelError("", e);

                await LoadDropdowns(model);
                return View(model);
            }

            await _service.AddAsync(dto);

            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Edit(int id)
        {
            var data = await _service.GetByIdAsync(id);

            if (data == null)
                return NotFound();

            var model = new AppointmentViewModel
            {
                Appointment = data
            };

            await LoadDropdowns(model);

            return View(model);
        }
        //Edit
        [HttpPost]
        public async Task<IActionResult> Edit(AppointmentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdowns(model);
                return View(model);
            }

            var dto = model.Appointment;

            var errors = await _validator.ValidateAsync(dto);

            if (errors.Any())
            {
                foreach (var e in errors)
                    ModelState.AddModelError("", e);

                await LoadDropdowns(model);
                return View(model);
            }

            await _service.UpdateAsync(dto);

            return RedirectToAction("Index");
        }
        //Details of Appointment
        public async Task<IActionResult> Details(int id)
        {
            var appointment = await _service.GetByIdAsync(id);

            if (appointment == null)
                return NotFound();

            return View(appointment);
        }
        //  DELETE Appointment
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction("Index");
        }

        //  DROPDOWNS 
        private async Task LoadDropdowns(AppointmentViewModel model)
        {
            model.Patients = (await _patientService.GetAllPatientsAsync())
                .Select(p => new SelectListItem
                {
                    Value = p.PatientId.ToString(),
                    Text = p.Name
                }).ToList();

            model.Doctors = (await _doctorService.GetAllDoctorsAsync())
                .Select(d => new SelectListItem
                {
                    Value = d.DoctorId.ToString(),
                    Text = d.Name
                }).ToList();

            model.Statuses = Enum.GetValues(typeof(AppointmentStatus))
                .Cast<AppointmentStatus>()
                .Select(s => new SelectListItem
                {
                    Value = s.ToString(),
                    Text = s.ToString()
                }).ToList();
        }
    }
}
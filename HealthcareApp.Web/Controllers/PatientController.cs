using HealthcareApp.BLL.DTOs;
using HealthcareApp.BLL.Interfaces;
using HealthcareApp.BLL.Validation;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace HealthcareApp.Web.Controllers
{
    public class PatientController : Controller
    {
        private readonly IPatientService _patientService;

        public PatientController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        // ================= INDEX =================

        public async Task<IActionResult> Index(string search)
        {
            var patients = await _patientService.GetAllPatientsAsync();

            if (!string.IsNullOrWhiteSpace(search))
            {
                patients = patients.Where(p =>
                    p.Name.Contains(search) ||
                    p.PhoneNumber.Contains(search) ||
                    p.Email.Contains(search)
                ).ToList();
            }

            return View(patients);   // ✅ DTO list
        }

      

        // ================= CREATE =================
        [HttpGet]
        public IActionResult Create()
        {
            return View(new PatientDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PatientDto dto)
        {
            // ✅ DataAnnotation validation
            if (!ModelState.IsValid)
                return View(dto);

            var existingPatients = await _patientService.GetAllPatientsAsync();

            var errors = PatientValidator.Validate(dto, existingPatients);

            if (errors.Count > 0)
            {
                foreach (var error in errors)
                    ModelState.AddModelError("", error);

                return View(dto);
            }

            await _patientService.AddPatientAsync(dto);

            return RedirectToAction("Index");
        }

        // ================= EDIT =================
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var dto = await _patientService.GetPatientByIdAsync(id);

            if (dto == null)
                return NotFound();

            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PatientDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var existingPatients = await _patientService.GetAllPatientsAsync();

            var errors = PatientValidator.Validate(dto, existingPatients);

            if (errors.Count > 0)
            {
                foreach (var error in errors)
                    ModelState.AddModelError("", error);

                return View(dto);
            }

            await _patientService.UpdatePatientAsync(dto);

            return RedirectToAction("Index");
        }

        // ================= DETAILS =================
        public async Task<IActionResult> Details(int id)
        {
            var dto = await _patientService.GetPatientByIdAsync(id);

            if (dto == null)
                return NotFound();

            return View(dto);
        }

        // ================= DELETE =================
        public async Task<IActionResult> Delete(int id)
        {
            await _patientService.DeletePatientAsync(id);
            return RedirectToAction("Index");
        }
    }
}
using HealthcareApp.BLL.DTOs;
using HealthcareApp.BLL.Interfaces;
using HealthcareApp.DAL;
using HealthcareApp.Entities;

namespace HealthcareApp.BLL.Services
{
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _repo;

        public PatientService(IPatientRepository repo)
        {
            _repo = repo;
        }
        //Get All Patients
        public async Task<List<PatientDto>> GetAllPatientsAsync()
        {
            var patients = await _repo.GetAllAsync();

            return patients.Select(p => new PatientDto
            {
                PatientId = p.PatientId,
                Name = p.Name,
                Age = p.Age,
                Gender = p.Gender,
                PhoneNumber = p.PhoneNumber,
                Email = p.Email,
                MedicalNotes = p.MedicalNotes
            }).ToList();
        }
        //get Patient Details by using ID
        public async Task<PatientDto?> GetPatientByIdAsync(int id)
        {
            var p = await _repo.GetByIdAsync(id);

            if (p == null) return null;

            return new PatientDto
            {
                PatientId = p.PatientId,
                Name = p.Name,
                Age = p.Age,
                Gender = p.Gender,
                PhoneNumber = p.PhoneNumber,
                Email = p.Email,
                MedicalNotes = p.MedicalNotes
            };
        }
        //Add Patiwent
        public async Task AddPatientAsync(PatientDto dto)
        {
            var entity = new Patient
            {
                Name = dto.Name,
                Age = dto.Age,
                Gender = dto.Gender,
                PhoneNumber = dto.PhoneNumber,
                Email = dto.Email,
                MedicalNotes = dto.MedicalNotes
            };

            await _repo.AddAsync(entity);
        }
        //Update Patient
        public async Task UpdatePatientAsync(PatientDto dto)
        {
            var entity = await _repo.GetByIdAsync(dto.PatientId);

            if (entity == null)
                return;

            entity.Name = dto.Name;
            entity.Age = dto.Age;
            entity.Gender = dto.Gender;
            entity.PhoneNumber = dto.PhoneNumber;
            entity.Email = dto.Email;
            entity.MedicalNotes = dto.MedicalNotes;

            await _repo.UpdateAsync(entity);
        }
      

        public async Task DeletePatientAsync(int id)
        {
            await _repo.DeleteAsync(id);
        }
    }
}
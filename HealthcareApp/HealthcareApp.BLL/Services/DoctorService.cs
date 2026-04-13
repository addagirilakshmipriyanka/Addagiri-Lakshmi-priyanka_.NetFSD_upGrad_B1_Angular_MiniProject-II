using HealthcareApp.BLL.DTOs;
using HealthcareApp.BLL.Interfaces;
using HealthcareApp.BLL.Validation;
using HealthcareApp.DAL;
using HealthcareApp.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HealthcareApp.BLL.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _repo;

        public DoctorService(IDoctorRepository repo)
        {
            _repo = repo;
        }

        // Get All Doctor Details
        public async Task<List<DoctorDto>> GetAllDoctorsAsync()
        {
            var doctors = await _repo.GetAllAsync();

            return doctors.Select(d => new DoctorDto
            {
                DoctorId = d.DoctorId,
                Name = d.Name,
                Specialization = d.Specialization,
                AvailableTimeSlot = d.AvailableTimeSlot
            }).ToList();
        }

        public async Task<DoctorDto?> GetDoctorByIdAsync(int id)
        {
            var d = await _repo.GetByIdAsync(id);
            if (d == null) return null;

            return new DoctorDto
            {
                DoctorId = d.DoctorId,
                Name = d.Name,
                Specialization = d.Specialization,
                AvailableTimeSlot = d.AvailableTimeSlot
            };
        }
        //Add Doctor
        public async Task AddDoctorAsync(DoctorDto doctorDto)
        {
            DoctorValidator.Validate(doctorDto);

            var existingDoctors = await GetAllDoctorsAsync();
            DoctorValidator.ValidateForCreate(doctorDto, existingDoctors);

            var doctor = new Doctor
            {
                Name = doctorDto.Name,
                Specialization = doctorDto.Specialization,
                AvailableTimeSlot = doctorDto.AvailableTimeSlot
            };

            await _repo.AddAsync(doctor);
        }
        //Update Doctor
        public async Task UpdateDoctorAsync(DoctorDto doctorDto)
        {
            DoctorValidator.Validate(doctorDto);

            var existingDoctors = await GetAllDoctorsAsync();

            var current = existingDoctors.FirstOrDefault(d => d.DoctorId == doctorDto.DoctorId);
            DoctorValidator.ValidateForEdit(doctorDto, existingDoctors);
            var doctor = new Doctor
            {
                DoctorId = doctorDto.DoctorId,
                Name = doctorDto.Name,
                Specialization = doctorDto.Specialization,
                AvailableTimeSlot = doctorDto.AvailableTimeSlot
            };

            await _repo.UpdateAsync(doctor);
        }
        //Delete Doctor
        public async Task DeleteDoctorAsync(int id)
        {
            await _repo.DeleteAsync(id);
        }
    }
}
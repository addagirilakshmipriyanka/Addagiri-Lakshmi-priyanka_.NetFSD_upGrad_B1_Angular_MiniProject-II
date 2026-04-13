using HealthcareApp.BLL.DTOs;
using HealthcareApp.BLL.Interfaces;
using HealthcareApp.DAL;
using HealthcareApp.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HealthcareApp.BLL.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _repo;

        public AppointmentService(IAppointmentRepository repo)
        {
            _repo = repo;
        }

        // Get All details
        public async Task<List<AppointmentDto>> GetAllAsync()
        {
            var data = await _repo.GetAllAsync();

            return data.Select(a => new AppointmentDto
            {
                AppointmentId = a.AppointmentId,
                PatientId = a.PatientId,
                DoctorId = a.DoctorId,
                PatientName = a.Patient != null ? a.Patient.Name : "",   
                DoctorName = a.Doctor != null ? a.Doctor.Name : "",
                Date = a.Date,
                TimeSlot = a.TimeSlot,
                Status = a.Status   
            }).ToList();
        }

        // Get Appointment Details by using ID
        public async Task<AppointmentDto?> GetByIdAsync(int id)
        {
            var a = await _repo.GetByIdAsync(id);

            if (a == null) return null;

            return new AppointmentDto
            {
                AppointmentId = a.AppointmentId,
                PatientId = a.PatientId,
                DoctorId = a.DoctorId,
                Date = a.Date,
                TimeSlot = a.TimeSlot,
                Status = a.Status   
            };
        }
        //Add Appointment
        public async Task AddAsync(AppointmentDto dto)
        {
            var entity = new Appointment
            {
                PatientId = dto.PatientId,
                DoctorId = dto.DoctorId,
                Date = dto.Date,
                TimeSlot = dto.TimeSlot,
                Status = dto.Status 
            };

            await _repo.AddAsync(entity);
        }

        // UPDATE Appointment
        public async Task UpdateAsync(AppointmentDto dto)
        {
            var entity = await _repo.GetByIdAsync(dto.AppointmentId);

            if (entity == null) return;

            entity.PatientId = dto.PatientId;
            entity.DoctorId = dto.DoctorId;
            entity.Date = dto.Date;
            entity.TimeSlot = dto.TimeSlot;
            entity.Status = dto.Status;  

            await _repo.UpdateAsync(entity);
        }

        // Delete Appointment
        public async Task DeleteAsync(int id)
        {
            await _repo.DeleteAsync(id);
        }
    }
}
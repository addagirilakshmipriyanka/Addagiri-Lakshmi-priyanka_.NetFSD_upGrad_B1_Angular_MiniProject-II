using HealthcareApp.BLL.DTOs;
using HealthcareApp.DAL;
using HealthcareApp.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HealthcareApp.BLL.Validation
{
    public class AppointmentValidator
    {
        private readonly IAppointmentRepository _repo;
        private readonly IDoctorRepository _doctorRepo;

        public AppointmentValidator(IAppointmentRepository repo, IDoctorRepository doctorRepo)
        {
            _repo = repo;
            _doctorRepo = doctorRepo;
        }

        public async Task<List<string>> ValidateAsync(AppointmentDto dto)
        {
            var errors = new List<string>();
            var all = await _repo.GetAllAsync();
           if (dto.Date.Value.Date < DateTime.Today)
            {
                errors.Add("You cannot book an appointment for a past date");
            }
            // DUPLICATE CHECK 
            if (all.Any(a =>
                a.AppointmentId != dto.AppointmentId &&
                a.DoctorId == dto.DoctorId &&
                a.Date == dto.Date &&
                a.TimeSlot == dto.TimeSlot))
            {
                errors.Add("Doctor already booked at this time.");
            }

            if (all.Any(a =>
                a.AppointmentId != dto.AppointmentId &&
                a.PatientId == dto.PatientId &&
                a.Date == dto.Date))
            {
                errors.Add("Patient already has appointment on this date.");
            }

            // DOCTOR VALIDATION 
            if (dto.DoctorId.HasValue)
            {
                var doctor = await _doctorRepo.GetByIdAsync(dto.DoctorId.Value);


                if (!string.IsNullOrWhiteSpace(doctor.AvailableTimeSlot) &&
                    !string.IsNullOrWhiteSpace(dto.TimeSlot))
                {
                    var docParts = doctor.AvailableTimeSlot.Split('-');
                    var slotParts = dto.TimeSlot.Split('-');

                    if (docParts.Length == 2 && slotParts.Length == 2)
                    {
                        TimeSpan.TryParse(docParts[0], out var docStart);
                        TimeSpan.TryParse(docParts[1], out var docEnd);

                        TimeSpan.TryParse(slotParts[0], out var start);
                        TimeSpan.TryParse(slotParts[1], out var end);

                        if (start >= end)
                            errors.Add("Invalid time");

                        if (start < docStart || end > docEnd)
                            errors.Add($"Doctor available time is {docStart:hh\\:mm} - {docEnd:hh\\:mm}");
                    }
                }
            }

            // ENUM VALIDATION
            if (!Enum.IsDefined(typeof(AppointmentStatus), dto.Status))
                errors.Add("Invalid status");

            return errors;
        }
    }
}
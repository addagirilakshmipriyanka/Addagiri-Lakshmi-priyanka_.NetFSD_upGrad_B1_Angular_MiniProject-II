using System;
using HealthcareApp.BLL.DTOs;
using System.Collections.Generic;
using System.Linq;

namespace HealthcareApp.BLL.Validation
{
    public class DoctorValidator
    {
        // BASIC VALIDATION
        public static void Validate(DoctorDto doctor)
        {
           if (doctor == null)
                throw new Exception("Doctor data is required");

            if (string.IsNullOrWhiteSpace(doctor.Name))
                throw new Exception("Doctor name is required");

            if (string.IsNullOrWhiteSpace(doctor.Specialization))
                throw new Exception("Specialization is required");

            if (string.IsNullOrWhiteSpace(doctor.AvailableTimeSlot))
                throw new Exception("Available time slot is required");

            ValidateTimeSlotFormat(doctor.AvailableTimeSlot);
          
        }
          
        //  TIME FORMAT + RANGE VALIDATION 
        private static void ValidateTimeSlotFormat(string timeSlot)
        {
            var parts = timeSlot.Split('-');

            if (parts.Length != 2)
                throw new Exception("Time must be in HH:mm-HH:mm format");

            if (!TimeSpan.TryParse(parts[0], out var startTime) ||
                !TimeSpan.TryParse(parts[1], out var endTime))
            {
                throw new Exception("Invalid time ");
            }

            if (startTime < TimeSpan.Zero || endTime > new TimeSpan(24, 0, 0))
                throw new Exception("Time must be between 00:00 and 24:00");

            if (startTime >= endTime)
                throw new Exception("Start time must be less than end time");
        }

        // CREATE VALIDATION
        public static void ValidateForCreate(
            DoctorDto doctor,
            List<DoctorDto> existingDoctors)
        {
            Validate(doctor);

            bool isDuplicate = existingDoctors.Any(d =>
                d.Name.Trim().Equals(doctor.Name.Trim(), StringComparison.OrdinalIgnoreCase) &&
                d.Specialization.Trim().Equals(doctor.Specialization.Trim(), StringComparison.OrdinalIgnoreCase)
            );

            if (isDuplicate)
                throw new Exception("Doctor already exists");
        }

        //  EDIT VALIDATION 
        public static void ValidateForEdit(
            DoctorDto doctor,
            List<DoctorDto> existingDoctors)
        {
            Validate(doctor);

            bool isDuplicate = existingDoctors.Any(d =>
                d.DoctorId != doctor.DoctorId &&
                d.Name.Trim().Equals(doctor.Name.Trim(), StringComparison.OrdinalIgnoreCase) &&
                d.Specialization.Trim().Equals(doctor.Specialization.Trim(), StringComparison.OrdinalIgnoreCase)
            );

            if (isDuplicate)
                throw new Exception("Doctor already exists");
        }

        public static void ValidateAppointmentTimeAgainstDoctor(
            string doctorTimeSlot,
            string appointmentTimeSlot)
        {
            var docParts = doctorTimeSlot.Split('-');
            var slotParts = appointmentTimeSlot.Split('-');

            if (docParts.Length != 2 || slotParts.Length != 2)
                throw new Exception("Invalid time format");

            var docStart = TimeSpan.Parse(docParts[0]);
            var docEnd = TimeSpan.Parse(docParts[1]);

            var start = TimeSpan.Parse(slotParts[0]);
            var end = TimeSpan.Parse(slotParts[1]);

            if (start >= end)
                throw new Exception("Invalid appointment time: start must be less than end");

            if (start < docStart || end > docEnd)
                throw new Exception(
                    $"Doctor available time is {docStart:hh\\:mm} - {docEnd:hh\\:mm}"
                );
        }
    }
}
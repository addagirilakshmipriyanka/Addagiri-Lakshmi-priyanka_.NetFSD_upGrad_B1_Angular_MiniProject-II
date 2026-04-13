using HealthcareApp.BLL.DTOs;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace HealthcareApp.BLL.Validation
{
    public class PatientValidator
    {
        public static List<string> Validate(PatientDto patient, List<PatientDto> existingPatients)
        {
            var errors = new List<string>();

            // ================= BASIC VALIDATION =================
            if (string.IsNullOrWhiteSpace(patient.Name))
                errors.Add("Name is required");

            if (!patient.Age.HasValue)
                errors.Add("Age is required");
            else if (patient.Age < 1 || patient.Age > 120)
                errors.Add("Age must be between 1 and 120");

            if (string.IsNullOrWhiteSpace(patient.Gender))
                errors.Add("Gender is required");

            if (string.IsNullOrWhiteSpace(patient.PhoneNumber))
                errors.Add("Phone number is required");
            else
            {
                var phone = patient.PhoneNumber.Trim();

                if (phone.Length != 10)
                    errors.Add("Phone number must be exactly 10 digits");
                else if (!Regex.IsMatch(phone, @"^[6-9]\d{9}$"))
                    errors.Add("Phone number must start with 6-9");
            }

            if (string.IsNullOrWhiteSpace(patient.Email))
                errors.Add("Email is required");
            else if (!Regex.IsMatch(patient.Email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                errors.Add("Invalid email format");

            if (string.IsNullOrWhiteSpace(patient.MedicalNotes))
                errors.Add("Medical notes are required");

            // ================= DUPLICATE CHECK FIXED =================
            if (existingPatients != null)
            {
                // Ignore CURRENT patient using PatientId (VERY IMPORTANT FIX)
                bool isDuplicate = existingPatients.Any(p =>
                    p.PatientId != patient.PatientId &&
                    p.Name != null &&
                    p.PhoneNumber != null &&
                    p.Name.Equals(patient.Name, System.StringComparison.OrdinalIgnoreCase) &&
                    p.PhoneNumber.Equals(patient.PhoneNumber, System.StringComparison.OrdinalIgnoreCase)
                );

                if (isDuplicate)
                    errors.Add("Patient already exists with same name and phone number");

                // Phone duplicate check (ignore self)
                bool phoneExists = existingPatients.Any(p =>
                    p.PatientId != patient.PatientId &&
                    p.PhoneNumber != null &&
                    p.PhoneNumber.Equals(patient.PhoneNumber, System.StringComparison.OrdinalIgnoreCase)
                );

                if (phoneExists)
                    errors.Add("This phone number is already registered");
            }

            return errors;
        }
    }
}
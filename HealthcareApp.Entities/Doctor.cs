// File: Doctor.cs
using System.ComponentModel.DataAnnotations;

namespace HealthcareApp.Entities
{
        public class Doctor
        {

        [Key]
        public int DoctorId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public string AvailableTimeSlot { get; set; } = string.Empty;
        
    }
}

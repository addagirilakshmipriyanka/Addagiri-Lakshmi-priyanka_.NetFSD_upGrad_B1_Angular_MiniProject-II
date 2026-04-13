using System.ComponentModel.DataAnnotations;

namespace HealthcareApp.BLL.DTOs
{
    public class DoctorDto
    {
        public int DoctorId { get; set; }

        [Required(ErrorMessage = "Doctor name is required")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Specialization is required")]
        public string Specialization { get; set; } = string.Empty;

        [Required(ErrorMessage = "Available time slot is required")]
        public string AvailableTimeSlot { get; set; } = string.Empty;
    }
}
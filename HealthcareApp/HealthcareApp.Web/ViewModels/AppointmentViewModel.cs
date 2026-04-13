using HealthcareApp.BLL.DTOs;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace HealthcareApp.Web.Models
{
    public class AppointmentViewModel
    {
        public AppointmentDto Appointment { get; set; } = new AppointmentDto();

        public List<AppointmentDto> Appointments { get; set; } = new();

        public List<SelectListItem> Patients { get; set; } = new();
        public List<SelectListItem> Doctors { get; set; } = new();
        public List<SelectListItem> Statuses { get; set; } = new();

        public DateTime? FilterDate { get; set; }
        public string? FilterStatus { get; set; }
    }
}
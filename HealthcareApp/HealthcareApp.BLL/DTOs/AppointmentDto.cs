using HealthcareApp.Entities;
using System;
using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace HealthcareApp.BLL.DTOs
{
    public class AppointmentDto
    {

            public int AppointmentId { get; set; }

            [Required(ErrorMessage = "Patient is required")]
            public int? PatientId { get; set; }

            public Patient? Patient { get; set; }

            [Required(ErrorMessage = "Doctor is required")]
            public int? DoctorId { get; set; }
            public string? PatientName { get; set; }  
            public string? DoctorName{get; set;}
            public Doctor? Doctor { get; set; }
        //Date is required
            [Required(ErrorMessage = "Date is required")]
            [DataType(DataType.Date)]
            public DateTime? Date { get; set; }
        //Time is required
            [Required(ErrorMessage = "Time is required")]
            public string TimeSlot { get; set; }

    //Appointment Status is required
           [Required(ErrorMessage = "Status is required")]
     public AppointmentStatus Status { get; set; }
}
    }
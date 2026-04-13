using HealthcareApp.BLL.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using HealthcareApp.BLL.DTOs;

namespace HealthcareApp.BLL.Interfaces
{
    public interface IPatientService
    {
        Task<List<PatientDto>> GetAllPatientsAsync();
        Task<PatientDto?> GetPatientByIdAsync(int id);
        Task AddPatientAsync(PatientDto patient);
        Task UpdatePatientAsync(PatientDto patient);
        Task DeletePatientAsync(int id);
    }
}
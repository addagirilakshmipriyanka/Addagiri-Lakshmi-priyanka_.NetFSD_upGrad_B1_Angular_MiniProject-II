using System;
using System.Collections.Generic;
using System.Text;
using HealthcareApp.BLL.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HealthcareApp.BLL.Interfaces
{
    public interface IDoctorService
    {
        Task<List<DoctorDto>> GetAllDoctorsAsync();
        Task<DoctorDto?> GetDoctorByIdAsync(int id);
        Task AddDoctorAsync(DoctorDto doctor);
        Task UpdateDoctorAsync(DoctorDto doctor);
        Task DeleteDoctorAsync(int id);
    }
}
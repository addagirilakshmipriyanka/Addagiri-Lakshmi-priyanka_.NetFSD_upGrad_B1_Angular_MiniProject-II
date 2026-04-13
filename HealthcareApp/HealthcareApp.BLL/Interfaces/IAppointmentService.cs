using System;
using System.Collections.Generic;
using System.Text;
using HealthcareApp.BLL.DTOs;
using System.Threading.Tasks;

namespace HealthcareApp.BLL.Interfaces
{
    public interface IAppointmentService
    {
        Task<List<AppointmentDto>> GetAllAsync();
        Task<AppointmentDto?> GetByIdAsync(int id);
        Task AddAsync(AppointmentDto dto);
        Task UpdateAsync(AppointmentDto dto);
        Task DeleteAsync(int id);
    }
}
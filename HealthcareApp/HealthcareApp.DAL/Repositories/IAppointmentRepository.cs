using System;
using System.Collections.Generic;
using System.Text;
using HealthcareApp.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HealthcareApp.DAL
{
    public interface IAppointmentRepository
    {
        Task<List<Appointment>> GetAllAsync();
        Task<Appointment?> GetByIdAsync(int id);
        Task AddAsync(Appointment appointment);
        Task UpdateAsync(Appointment appointment);
        Task DeleteAsync(int id);
    }
}
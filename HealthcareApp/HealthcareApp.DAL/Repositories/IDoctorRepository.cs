using HealthcareApp.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HealthcareApp.DAL
{
    public interface IDoctorRepository
    {
        Task<List<Doctor>> GetAllAsync();
        Task<Doctor?> GetByIdAsync(int id);
        Task AddAsync(Doctor doctor);
        Task UpdateAsync(Doctor doctor);
        Task DeleteAsync(int id);
    }
}
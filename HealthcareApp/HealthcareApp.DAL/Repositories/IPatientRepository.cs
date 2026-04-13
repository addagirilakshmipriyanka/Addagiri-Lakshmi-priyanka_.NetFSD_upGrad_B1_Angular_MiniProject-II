using System;
using System.Collections.Generic;
using System.Text;
using HealthcareApp.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HealthcareApp.DAL
{
    public interface IPatientRepository
    {
        Task<List<Patient>> GetAllAsync();
        Task<Patient?> GetByIdAsync(int id);
        Task AddAsync(Patient patient);
        Task UpdateAsync(Patient patient);
        Task DeleteAsync(int id);
    }
}
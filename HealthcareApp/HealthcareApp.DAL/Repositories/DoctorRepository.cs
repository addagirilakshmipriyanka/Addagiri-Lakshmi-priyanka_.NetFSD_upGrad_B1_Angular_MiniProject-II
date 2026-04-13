using HealthcareApp.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HealthcareApp.DAL
{
    public class DoctorRepository : IDoctorRepository
    {
        // EF Core database context
        private readonly AppDbContext _context;

        // Constructor injection of the DbContext
        public DoctorRepository(AppDbContext context)
        {
            _context = context;
        }
        // Retrieves all doctors from the database asynchronously
        public async Task<List<Doctor>> GetAllAsync()
        {
            return await _context.Doctors.ToListAsync();
        }

        // Retrieves a doctor by primary key (ID) asynchronously
        public async Task<Doctor?> GetByIdAsync(int id)
        {
            return await _context.Doctors.FindAsync(id);
        }
        // Adds a new doctor to the database
        public async Task AddAsync(Doctor doctor)
        {
            try
            {
                await _context.Doctors.AddAsync(doctor); 
                await _context.SaveChangesAsync(); 
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding doctor", ex); 
            }
        }

        public async Task UpdateAsync(Doctor doctor)
        {
            var existing = await _context.Doctors.FindAsync(doctor.DoctorId);

            if (existing == null)
                throw new Exception("Doctor not found");

            existing.Name = doctor.Name;
            existing.Specialization = doctor.Specialization;
            existing.AvailableTimeSlot = doctor.AvailableTimeSlot;

            await _context.SaveChangesAsync();
        }

        // Deletes a doctor by ID from the database
        public async Task DeleteAsync(int id)
        {
            try
            {
                var doctor = await _context.Doctors.FindAsync(id); 
                if (doctor != null)
                {
                    _context.Doctors.Remove(doctor); 
                    await _context.SaveChangesAsync(); 
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting doctor", ex); 
            }
        }
    }
}
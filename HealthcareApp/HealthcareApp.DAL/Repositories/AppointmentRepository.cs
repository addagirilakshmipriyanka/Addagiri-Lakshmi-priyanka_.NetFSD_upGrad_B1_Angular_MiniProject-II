 using System;
using System.Collections.Generic;
using System.Text;
using HealthcareApp.Entities;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace HealthcareApp.DAL
{
    public class AppointmentRepository : IAppointmentRepository
    {
        // EF Core database context
        private readonly AppDbContext _context;

        // Constructor injection of DbContext
        public AppointmentRepository(AppDbContext context)
        {
            _context = context;
        }

        // Retrieves all appointments along with related Patient and Doctor
        public async Task<List<Appointment>> GetAllAsync()
        {
            return await _context.Appointments
                                 .Include(a => a.Patient) 
                                 .Include(a => a.Doctor)  
                                 .ToListAsync();
        }

        // Retrieves a specific appointment by ID with related Patient and Doctor
        public async Task<Appointment?> GetByIdAsync(int id)
        {
            return await _context.Appointments
                                 .Include(a => a.Patient) 
                                 .Include(a => a.Doctor)  
                                 .FirstOrDefaultAsync(a => a.AppointmentId == id); 
        }

        // Adds a new appointment to the database
        public async Task AddAsync(Appointment appointment)
        {
            try
            {
                await _context.Appointments.AddAsync(appointment); 
                await _context.SaveChangesAsync(); 
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding appointment", ex); 
            }
        }
        // Updates an existing appointment in the database
        public async Task UpdateAsync(Appointment appointment)
        {
            try
            {
                _context.Appointments.Update(appointment); 
                await _context.SaveChangesAsync(); 
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating appointment", ex); 
            }
        }

        // Deletes an appointment by ID from the database
        public async Task DeleteAsync(int id)
        {
            try
            {
                var appointment = await _context.Appointments.FindAsync(id); 
                if (appointment != null)
                {
                    _context.Appointments.Remove(appointment); 
                    await _context.SaveChangesAsync(); 
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting appointment", ex);
            }
        }
    }
}
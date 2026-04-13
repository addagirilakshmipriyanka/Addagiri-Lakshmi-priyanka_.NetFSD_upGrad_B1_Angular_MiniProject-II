using System;
using System.Collections.Generic;
using System.Text;
using HealthcareApp.Entities;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace HealthcareApp.DAL
{
    public class PatientRepository : IPatientRepository
    {
        // EF Core database context
        private readonly AppDbContext _context;

        // Constructor injection of the DbContext
        public PatientRepository(AppDbContext context)
        {
            _context = context;
        }

        // Retrieves all patients from the database asynchronously
        public async Task<List<Patient>> GetAllAsync()
        {
            return await _context.Patients.ToListAsync();
        }
        // Retrieves a patient by primary key (ID) asynchronously
        public async Task<Patient?> GetByIdAsync(int id)
        {
            return await _context.Patients.FindAsync(id);
        }

        // ================= ADD PATIENT =================
        // Adds a new patient to the database
        public async Task AddAsync(Patient patient)
        {
            try
            {
                await _context.Patients.AddAsync(patient); 
                await _context.SaveChangesAsync(); 
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding patient", ex); 
            }
        }
        public async Task UpdateAsync(Patient patient)
        {
            try
            {
                // Find the existing patient from the database
                var existingPatient = await _context.Patients.FindAsync(patient.PatientId);
                if (existingPatient == null)
                    throw new Exception("Patient not found");

                //  Update its properties
                existingPatient.Name = patient.Name;
                existingPatient.Age = patient.Age;
                existingPatient.PhoneNumber = patient.PhoneNumber;

                //  Save changes
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating patient", ex);
            }
        }
        
        // Deletes a patient by ID from the database
        public async Task DeleteAsync(int id)
        {
            try
            {
                var patient = await _context.Patients.FindAsync(id); 
                if (patient != null)
                {
                    _context.Patients.Remove(patient);
                    await _context.SaveChangesAsync(); 
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting patient", ex); 
            }
        }
    }
}
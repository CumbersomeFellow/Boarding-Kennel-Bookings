using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using BoardingKennelBookings.Components.Data;
using BoardingKennelBookings.Components.Models;

namespace BoardingKennelBookings.Components.Services
{
    public class DogService
    {
        private readonly KennelContext _context;

        public DogService(KennelContext context)
        {
            _context = context;
        }

        public async Task<Dog> CreateDogAsync(Dog Dog)
        {
            _context.Dogs.Add(Dog);

            await _context.SaveChangesAsync();

            return Dog;
        }

        public async Task<Dog?> GetDog(Guid dogID)
        {
            return await _context.Dogs.FirstOrDefaultAsync(d => d.ID == dogID);
        }
        public async Task<List<Dog>> GetAllDogsAsync()
        {
            return await _context.Dogs// optional, include the customer info
                .ToListAsync();
        }

        public async Task<List<Dog>> GetOwnerDogsAsync(Guid OwnerID)
        {
            return await _context.Dogs
                .Where(d => d.OwnerID == OwnerID)
                .ToListAsync();
        }

        public async Task<Dog?> UpdateDog(Dog updatedDog)
        {
            var existingDog = await _context.Dogs.FirstOrDefaultAsync(x => x.ID == updatedDog.ID);
            if (existingDog == null)
            {
                return null;
            }

            existingDog.DogName = updatedDog.DogName;
            existingDog.Breed = updatedDog.Breed;
            existingDog.OwnerID = updatedDog.OwnerID;
            existingDog.Food = updatedDog.Food;
            existingDog.IsNeutered = updatedDog.IsNeutered;
            existingDog.Age = updatedDog.Age;
            existingDog.MedicalNotes = updatedDog.MedicalNotes; 
            existingDog.VacinationCertificateImage = updatedDog.VacinationCertificateImage;
            existingDog.Notes = updatedDog.Notes;
         
            await _context.SaveChangesAsync();
            return existingDog;
        }

        public string GetNameFromDog(Dog dog)
        {
            return dog.DogName;
        }
    }
}
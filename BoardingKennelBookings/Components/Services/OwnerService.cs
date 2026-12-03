using BoardingKennelBookings.Components.Data;
using BoardingKennelBookings.Components.Models;
using Microsoft.EntityFrameworkCore;

namespace BoardingKennelBookings.Components.Services
{
    public class OwnerService
    {
        private readonly KennelContext _context;

        public OwnerService(KennelContext context)
        {
            _context = context;
        }

        public async Task<Owner> CreateOwnerAsync(Owner Owner)
        {
            _context.Owners.Add(Owner);

            await _context.SaveChangesAsync();

            return Owner;
        }

        public async Task<Owner?> UpdateOwnerAsync(Owner updated)
        {
            var existing = await _context.Owners.FirstOrDefaultAsync(x => x.OwnerID == updated.OwnerID);
            if (existing == null)
            {
                return null;
            }

            existing.FirstName = updated.FirstName;
            existing.LastName = updated.LastName;
            existing.Email = updated.Email;
            existing.ContactNumber = updated.ContactNumber;
            existing.AddressLine1 = updated.AddressLine1;
            existing.AddressLine2 = updated.AddressLine2;
            existing.TownCity = updated.TownCity;
            existing.Postcode = updated.Postcode;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<List<Owner>> GetAllOwnersAsync()
        {
            return await _context.Owners
                .ToListAsync();
        }

        public async Task<Owner?> FindOwnerByID(Guid ownerID)
        {
            return await _context.Owners.FirstOrDefaultAsync(x => x.OwnerID == ownerID);
        }

        public async Task<List<Owner?>> FindOwnersByNameAsync(string name)
        {
            List<Owner> sameFirstNames = new();
            List<Owner> sameLastNames = new();
            List<Owner> allResults = new();

            sameFirstNames = await _context.Owners.Where(owner => owner.FirstName == name).ToListAsync();
            sameLastNames = await _context.Owners.Where(owner => owner.LastName == name).ToListAsync();

            allResults.AddRange(sameFirstNames);
            allResults.AddRange(sameLastNames);

            return allResults;
        }

        public string GetNameFromOwner(Owner owner)
        {
            return owner.FirstName + " " + owner.LastName;
        }
    }
}
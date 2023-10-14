using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MySiteShared.Helpers;
using MySiteShared.Models.Responses;
using MySiteShared.Services.Interfaces;
using MySiteWebApi.Database.DatabaseContexts;

namespace MySiteWebApi.Services.Implementations
{
    public class PersonalDataService : IPersonalDataService
    {
        private readonly AppDbContext _dbContext;

        public PersonalDataService(AppDbContext db)
        {
            _dbContext = db;
        }

        public async Task<BasicPersonalDataResponse> GetBasicDataAsync()
        {
            var basicDataFromDb = await _dbContext.PersonalData
                .Include(p => p.PersonalDataDescriptionLines)
                .FirstOrDefaultAsync();

            return new BasicPersonalDataResponse
            {
                Name = basicDataFromDb.Name,
                PersonalDataDescriptionLines = basicDataFromDb.PersonalDataDescriptionLines.OrderBy(p => p.Priority)
                        .ToPersonalDataDescriptionLineResponseList(),
                PhotoPath = basicDataFromDb.PhotoPath
            };
        }

        public async Task<ContactResponse> GetContactDataAsync()
            => await _dbContext.PersonalData
                .Select(p => new ContactResponse
                {
                    Github = p.GitHub,
                    LinkedIn = p.LinkedIn,
                    Residance = p.Residance,
                    Email = p.Email,
                    Phone = p.Phone
                })
                .FirstOrDefaultAsync();
    }
}
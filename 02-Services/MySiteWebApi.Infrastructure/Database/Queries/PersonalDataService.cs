using Microsoft.EntityFrameworkCore;
using MySiteShared.Models.Responses;
using MySiteWebApi.Domain.Database.Queries;
using MySiteWebApi.Infrastructure.Database.DatabaseContexts;
using MySiteWebApi.Infrastructure.Mappers;

namespace MySiteWebApi.Infrastructure.Database.Queries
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
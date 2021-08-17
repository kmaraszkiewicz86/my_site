using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using MySiteShared.Helpers;
using MySiteShared.Models.Responses;
using MySiteShared.Core;
using MySiteShared.Services.Interfaces;

namespace MySiteShared.Services.Implementations
{
    public class PersonalDataService: IPersonalDataService
    {
        private readonly AppDbContext _db;

        public PersonalDataService(AppDbContext db)
        {
            _db = db;
        }

        public BasicPersonalDataResponse GetBasicData()
        {
            var basicDataFromDb = _db.PersonalData
                .Include(p => p.PersonalDataDescriptionLines)
                .FirstOrDefault();

            return new BasicPersonalDataResponse
            {
                Name = basicDataFromDb.Name,
                PersonalDataDescriptionLines = basicDataFromDb.PersonalDataDescriptionLines
                        .OrderBy(p => p.Priority)
                        .ToPersonalDataDescriptionLineResponseList(),
                PhotoPath = basicDataFromDb.PhotoPath
            };
        }
        
        public ContactResponse GetContactData()
        {
            return _db.PersonalData
                .Select(p => new ContactResponse
                {
                    Github = p.GitHub,
                    LinkedIn = p.LinkedIn,
                    Residance = p.Residance,
                    Email = p.Email,
                    Phone = p.Phone
                })
                .FirstOrDefault();
        }
    }
}
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using MySiteShared.Helpers;
using MySiteShared.Models.Responses;
using MySiteWebApi.Core;
using MySiteWebApi.Services.Interfaces;

namespace MySiteWebApi.Services.Implementations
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
                .Select(p => new
                {
                    Name = p.Name,
                    PersonalDataDescriptionLines = p.PersonalDataDescriptionLines,
                    PhotoPath = p.PhotoPath
                })
                .FirstOrDefault();

            return new BasicPersonalDataResponse
            {
                Name = basicDataFromDb.Name,
                PersonalDataDescriptionLines = basicDataFromDb.PersonalDataDescriptionLines
                        .ToPersonalDataDescriptionLineResponseList(),
                PhotoPath = basicDataFromDb.PhotoPath
            };
        }
        
        public ContactResponse GetContactData()
        {
            return _db.PersonalData
                .Select(p => new ContactResponse
                {
                    Residance = p.Residance,
                    Email = p.Email,
                    Phone = p.Phone
                })
                .FirstOrDefault();
        }
    }
}
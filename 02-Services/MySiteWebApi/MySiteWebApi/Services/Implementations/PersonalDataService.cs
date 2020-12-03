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

        public PersonalDataResponse Get()
        {
            return _db.PersonalData
                .Include(p => p.MainRoles)
                .Include(p => p.Services)
                .Include(p => p.PersonalDataDescriptionLines)
                .FirstOrDefault()
                .ToPersonalDataResponse();
        }

        public BasicPersonalDataResponse GetBasicData()
        {
            return _db.PersonalData
                .Include(p => p.MainRoles)
                .Select(p => new BasicPersonalDataResponse
                {
                    Name = p.Name,
                    MainRoles = p.MainRoles.OrderBy(m => m.Priority).Select(m => m.Name)
                })
                .FirstOrDefault();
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
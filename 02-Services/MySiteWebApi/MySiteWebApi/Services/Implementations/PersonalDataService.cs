using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using MySiteWebApi.Core;
using MySiteWebApi.Models.Converters.ResumeModels;
using MySiteWebApi.Models.PersonalDataModels.ResponseModels;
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

        public IEnumerable<PersonalDataResponse> GetAll()
        {
            return _db.PersonalData.Include(p => p.MainRoles)
                .Include(p => p.Services)
                .Include(p => p.PersonalDataDescriptionLines)
                .ToPersonalDataResponseList();
        }
    }
}

using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using MySiteShared.Helpers;
using MySiteShared.Models.Responses;
using MySiteShared.Core;
using MySiteShared.Services.Interfaces;

namespace MySiteShared.Services.Implementations
{
    public class ResumeService: IResumeService
    {
        private readonly AppDbContext _db;

        public ResumeService(AppDbContext db)
        {
            _db = db;
        }

        public ResumeResponse Get()
        {
            var personalData = _db.PersonalData.FirstOrDefault();

            return _db.Resumes
                .Include(r => r.Skills)
                .Include(r => r.Expirience)
                .ThenInclude(e => e.ExpirienceDescriptionLines)
                .Include(r => r.Education)
                .ThenInclude(e => e.EducationDescriptionLines)
                .FirstOrDefault()
                .ToEducationResponse(personalData);
        }
    }
}
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MySiteShared.Entities;
using MySiteShared.Helpers;
using MySiteShared.Models.Responses;
using MySiteShared.Services.Interfaces;
using MySiteWebApi.Database.DatabaseContexts;

namespace MySiteWebApi.Services.Implementations
{
    public class ResumeService : IResumeService
    {
        private readonly AppDbContext _db;

        public ResumeService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<ResumeResponse> GetAsync()
        {
            PersonalData personalData = await _db.PersonalData.FirstOrDefaultAsync();
            Resume resume = await _db.Resumes
                .Include(r => r.Skills)
                .Include(r => r.Expirience)
                .ThenInclude(e => e.ExpirienceDescriptionLines)
                .Include(r => r.Education)
                .ThenInclude(e => e.EducationDescriptionLines)
                .FirstOrDefaultAsync();


            return resume
                .ToEducationResponse(personalData);
        }
    }
}
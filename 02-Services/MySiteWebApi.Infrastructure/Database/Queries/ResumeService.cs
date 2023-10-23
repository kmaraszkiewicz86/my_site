using Microsoft.EntityFrameworkCore;
using MySiteShared.Models.Responses;
using MySiteWebApi.Domain.Database.Queries;
using MySiteWebApi.Domain.Entities;
using MySiteWebApi.Infrastructure.Database.DatabaseContexts;
using MySiteWebApi.Infrastructure.Mappers;

namespace MySiteWebApi.Infrastructure.Database.Queries
{
	public class ResumeService : IResumeService
    {
        private readonly AppDbContext _db;

        public ResumeService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<ResumeResponse?> GetAsync()
        {
            PersonalData? personalData = await _db.PersonalData.FirstOrDefaultAsync();
            Resume? resume = await _db.Resumes
                .Include(r => r.Skills)
                .Include(r => r.Expirience)
                .ThenInclude(e => e.ExpirienceDescriptionLines)
                .Include(r => r.Education)
                .ThenInclude(e => e.EducationDescriptionLines)
                .FirstOrDefaultAsync();

            return resume?
                .ToEducationResponse(personalData);
        }
    }
}
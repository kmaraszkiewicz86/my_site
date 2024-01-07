using Microsoft.EntityFrameworkCore;
using MySiteShared.Models.Responses;
using MySiteWebApi.Domain.Database.Queries;
using MySiteWebApi.Domain.Entities;
using MySiteWebApi.Domain.Enums;
using MySiteWebApi.Infrastructure.Database.DatabaseContexts;
using MySiteWebApi.Infrastructure.Mappers;

namespace MySiteWebApi.Infrastructure.Database.Queries
{
	public class ResumeQuery : IResumeQuery
    {
        private readonly AppDbContext _db;

        public ResumeQuery(AppDbContext db)
        {
            _db = db;
        }

        public async Task<ResumeResponse?> GetAsync(ApplicationLanguageType type)
        {
            PersonalData? personalData = await _db.PersonalData.FirstOrDefaultAsync();
            Resume? resume = await _db.Resumes
                .AsNoTracking()
                .Include(r => r.Skills)
                .Include(r => r.Expirience)
                .ThenInclude(e => e.ExpirienceDescriptionLines
                                    .Where(e => e.ApplicationLanguage.Code == type.ToString().ToLower()))
                .Include(r => r.Education
                                    .Where(e => e.ApplicationLanguage.Code == type.ToString().ToLower()))
                .ThenInclude(e => e.EducationDescriptionLines
                                    .Where(e => e.ApplicationLanguage.Code == type.ToString().ToLower()))
                .Include(r => r.Languages
                                    .Where(e => e.ApplicationLanguage.Code == type.ToString().ToLower()))
                .Include(r => r.Projects)
                .ThenInclude(r => r.DescriptionLines
                                    .Where(e => e.ApplicationLanguage.Code == type.ToString().ToLower()))
                .FirstOrDefaultAsync();

            return resume?
                .ToEducationResponse(personalData);
        }
    }
}
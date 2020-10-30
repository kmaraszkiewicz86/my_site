using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using MySiteShared.Models.Converters.ResumeModels;
using MySiteShared.Models.ResumeModels.ResponseModels;
using MySiteWebApi.Core;
using MySiteWebApi.Services.Interfaces;

namespace MySiteWebApi.Services.Implementations
{
    public class ResumeService: IResumeService
    {
        private readonly AppDbContext _db;

        public ResumeService(AppDbContext db)
        {
            _db = db;
        }

        public IEnumerable<ResumeResponse> GetAll()
        {
            return _db.Resumes.Include(r => r.Skills)
                .Include(r => r.Expirience)
                .ThenInclude(e => e.ExpirienceDescriptionLines)
                .Include(r => r.Education)
                .ThenInclude(e => e.EducationDescriptionLines)
                .ToEducationResponseList();
        }
    }
}
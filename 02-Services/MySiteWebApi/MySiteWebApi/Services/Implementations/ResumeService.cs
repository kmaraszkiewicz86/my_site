using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using MySiteWebApi.Core;
using MySiteWebApi.Models.Converters.ResumeModels;
using MySiteWebApi.Models.ResumeModels.ResponseModels;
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
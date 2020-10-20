using Microsoft.EntityFrameworkCore;
using MySiteWebApi.Models.ResumeModels.Entities;
using MySiteWebApi.Models.PersonalDataModels.Entities;
using MySiteWebApi.Helpers;

namespace MySiteWebApi.Core
{
    public class AppDbContext: DbContext
    {
        public DbSet<PersonalDataDescriptionLine> PersonalDataDescriptionLines { get; set; }

        public DbSet<ExpirienceDescriptionLine> ExpirienceDescriptionLines { get; set; }

        public DbSet<EducationDescriptionLine> EducationDescriptionLines { get; set; }

        public DbSet<Service> Services { get; set; }

        public DbSet<MainRole> MainRoles { get; set; }

        public DbSet<PersonalData> PersonalData { get; set; }

        public DbSet<Skill> Skills { get; set; }

        public DbSet<Expirience> Expiriences { get; set; }

        public DbSet<Education> Educations { get; set; }

        public DbSet<Resume> Resumes { get; set; }

        public AppDbContext(DbContextOptions options): base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            new PersonalDataModelBuilderHelper(modelBuilder)
                .AddMainEntity()
                .AddMainRoles()
                .AddPersonalDataDescriptionLines()
                .AddServices()
                .Build();

            new ResumeModelBuilderHelper(modelBuilder)
                .AddMainEntity()
                .AddEducationItems()
                .AddExpiriences()
                .AddSkills()
                .Build();

            base.OnModelCreating(modelBuilder);
        }
    }
}

using Microsoft.EntityFrameworkCore;
using MySiteWebApi.Models.ResumeModels.Entities;
using MySiteWebApi.Models.PersonalDataModels.Entities;
using MySiteWebApi.Helpers;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace MySiteWebApi.Core
{
    public class AppDbContext: IdentityDbContext<IdentityUser>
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

            modelBuilder.Entity<IdentityUser>().HasData(
                new IdentityUser
                {
                    Id = "d24dee06-8041-4b6e-b091-e95b38878d04",
                    UserName = "kmaraszkiewicz86",
                    NormalizedUserName = "KMARASZKIEWICZ86",
                    Email = "kmaraszkiewicz86@gmail.com",
                    NormalizedEmail = "KMARASZKIEWICZ86@GMAIL.COM",
                    EmailConfirmed = true,
                    PasswordHash = "AQAAAAEAACcQAAAAEAr3rH+mHrRThBBO0WM87D9dMV/pU2Hj/oogubj0Pvb90GJPWGWZKWNCFjpqJoEp1Q==",
                    SecurityStamp = "GNNQVUAGDKQWAAVH22JL6SQXWA5SVEYS",
                    ConcurrencyStamp = "5f9b2621-961d-4c5e-ab2e-6e7174ad563c"
                });

            base.OnModelCreating(modelBuilder);
        }
    }
}

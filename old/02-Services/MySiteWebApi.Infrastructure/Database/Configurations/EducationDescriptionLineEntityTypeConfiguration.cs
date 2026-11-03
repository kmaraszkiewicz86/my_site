using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MySiteWebApi.Domain.Entities;

namespace MySiteWebApi.Infrastructure.Database.Configurations
{
    public class EducationDescriptionLineEntityTypeConfiguration : IEntityTypeConfiguration<EducationDescriptionLine>
    {
        public void Configure(EntityTypeBuilder<EducationDescriptionLine> builder)
        {
            builder.HasOne(edl => edl.Education)
                .WithMany(e => e.EducationDescriptionLines)
                .HasForeignKey(edl => edl.EducationId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
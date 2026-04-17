using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Trava.Domain.Entities;

public class ItineraryActivityConfiguration : IEntityTypeConfiguration<ItineraryActivity>
{
    public void Configure(EntityTypeBuilder<ItineraryActivity> builder)
    {
        builder.ToTable("ItineraryActivity");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(a => a.Description)
            .HasMaxLength(2000);

        builder.Property(a => a.StartDate)
            .IsRequired();

        builder.Property(a => a.EndDate)
            .IsRequired();

        builder.Property(a => a.StartTime)
            .IsRequired();

        builder.Property(a => a.EndTime)
            .IsRequired();

        builder.Property(a => a.Type)
            .IsRequired();

        builder.Property(a => a.Status)
            .IsRequired();

        builder.Property(a => a.Notes)
            .HasMaxLength(2000);

        builder.Property(a => a.Tags)
            .HasMaxLength(500);

        //builder.HasOne(a => a.ItinerarySection)
        //    .WithMany(s => s.ItineraryActivity)
        //    .HasForeignKey(a => a.ItinerarySectionId)
        //    .OnDelete(DeleteBehavior.Restrict); 
    }
}

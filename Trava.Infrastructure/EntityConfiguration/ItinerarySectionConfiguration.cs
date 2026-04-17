using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Trava.Domain.Entities;

public class ItinerarySectionConfiguration : IEntityTypeConfiguration<ItinerarySection>
{
    public void Configure(EntityTypeBuilder<ItinerarySection> builder)
    {
        builder.ToTable("ItinerarySections");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(a => a.Description)
            .HasMaxLength(1000);

        builder.Property(a => a.Notes)
            .HasMaxLength(1000);

        builder.Property(a => a.Tags)
            .HasMaxLength(500);

        //builder.Property(a => a.StartDate)
        //    .IsRequired();

        //builder.Property(a => a.EndDate)
        //    .IsRequired();

        //builder.Property(a => a.StartTime)
        //    .IsRequired();

        //builder.Property(a => a.EndTime)
        //    .IsRequired();

        //builder.Property(a => a.Type)
        //    .IsRequired();

        //builder.Property(a => a.Status)
        //    .IsRequired();

        //builder.Property(a => a.IsDefaultSection)
        //    .IsRequired();

        //builder.HasOne(a => a.Travel)
        //    .WithMany(t => t.ItinerarySections)
        //    .HasForeignKey(a => a.TripId)
        //    .OnDelete(DeleteBehavior.Restrict); 

        //builder.HasMany(a => a.Activities)
        //    .WithOne(act => act.ItinerarySection)
        //    .HasForeignKey(act => act.ItinerarySectionId)
        //    .OnDelete(DeleteBehavior.Restrict);
    }
}

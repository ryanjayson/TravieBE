using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Trava.Domain.Entities;

public class TravelConfiguration : IEntityTypeConfiguration<Travel>
{
    public void Configure(EntityTypeBuilder<Travel> builder)
    {
        builder.ToTable("Travel");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(t => t.Description)
            .HasMaxLength(1000);

        //builder.Property(t => t.StartDate)
        //    .IsRequired();

        //builder.Property(t => t.EndDate)
        //    .IsRequired();

        //builder.Property(t => t.Type)
        //    .IsRequired();

        //builder.Property(t => t.Status)
        //    .IsRequired();

        //builder.Property(t => t.Budget)
        //    .HasColumnType("decimal(18,2)");

        //builder.Property(t => t.Notes)
        //    .HasMaxLength(2000);

        builder.Property(t => t.IsDeleted)
            .HasDefaultValue(false);

        builder.HasMany(t => t.ItinerarySections)
            .WithOne(a => a.Travel)
            .HasForeignKey(a => a.TravelId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}


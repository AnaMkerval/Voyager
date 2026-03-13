using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Voyager.Domain.Entity;

namespace Voyager.Persistance.Configurations
{
    public class TripConfiguration : IEntityTypeConfiguration<Trip>
    {

        public void Configure(EntityTypeBuilder<Trip> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Destination)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(x => x.Flag)
                .IsRequired()
                .HasMaxLength(10);

            builder.Property(x => x.Budget)
                .HasColumnType("decimal(18,2)");

            builder.HasMany(x => x.Categories)
                .WithOne(x => x.Trip)
                .HasForeignKey(x => x.TripId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.Expenses)
                .WithOne(x => x.Trip)
                .HasForeignKey(x => x.TripId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

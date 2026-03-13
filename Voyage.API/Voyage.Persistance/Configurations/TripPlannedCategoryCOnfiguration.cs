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
    public class TripPlannedCategoryCOnfiguration: IEntityTypeConfiguration<TripPlannedCategory>
    {
        public void Configure(EntityTypeBuilder<TripPlannedCategory> builder)
    {
        builder.HasKey(x => x.Id);

        
        builder.Property(x => x.BudgetAmount)
                .HasPrecision(18, 2);


            builder.HasIndex(x => new { x.TripId, x.Name })
            .IsUnique();
    }

}
}

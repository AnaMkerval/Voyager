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
    public class TripExpenseCOnfiguration : IEntityTypeConfiguration<TripExpense>
    {
        public void Configure(EntityTypeBuilder<TripExpense> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Amount)
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.Note)
                .HasMaxLength(250);
        }
    }
}

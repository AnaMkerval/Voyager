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
    public  class UserConfiguration: IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasMany(x => x.Trips)
                .WithOne(x => x.User)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

          
            var u1 = Guid.Parse("11111111-1111-1111-1111-111111111111");
            var u2 = Guid.Parse("22222222-2222-2222-2222-222222222222");

            builder.HasData(
                new User { Id = u1, Name = "Demo User" },
                new User { Id = u2, Name = "Demo User2" }
            );
        }
    }
}

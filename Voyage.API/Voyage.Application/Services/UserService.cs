using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Voyager.Application.Interfaces;
using Voyager.Application.ServiceInterfaces;
using Voyager.Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace Voyager.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IBaseRepo<User> _users;

        public UserService(IBaseRepo<User> users)
        {
            _users = users;
        }

        public async Task<User> GetOrCreateAsync(Guid userId)
        {
            var existing = await _users.Query().FirstOrDefaultAsync(u => u.Id == userId);
            if (existing != null) return existing;

            var user = new User
            {
                Id = userId,
                Name = "MVP User"
            };

            await _users.AddAsync(user);
            await _users.SaveChangesAsync();
            return user;
        }
    }
}

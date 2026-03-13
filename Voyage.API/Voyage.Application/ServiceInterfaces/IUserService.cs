using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Voyager.Domain.Entity;

namespace Voyager.Application.ServiceInterfaces
{
    public interface IUserService
    {
        Task<User> GetOrCreateAsync(Guid userId);
    }
}

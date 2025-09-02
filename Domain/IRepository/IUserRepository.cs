using Domain.Entities;
using Restaurants.Domain.Repositories.GenericRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.IRepository
{
    public interface IUserRepository : IGenericRepository<User>
    {

    }
}

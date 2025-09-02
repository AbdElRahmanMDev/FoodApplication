using Domain.Entities;
using Restaurants.Domain.Repositories.GenericRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
namespace Domain.Interfaces;

public interface IRecipeRepository : IGenericRepository<Category>
{


}

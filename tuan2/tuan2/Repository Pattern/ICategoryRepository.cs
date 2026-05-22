using System.Collections.Generic;
using tuan2.Models;

namespace tuan2.Repositories
{
    public interface ICategoryRepository
    {
        IEnumerable<Category> GetAllCategories();
    }
}

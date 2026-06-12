using System.Collections.Generic;
using System.Threading.Tasks;
using UnitConversion.API.Models;

namespace UnitConversion.API.Repositories
{
    public interface IUnitRepository
    {
        Task<UnitDefinition?> GetBySymbolAsync(string symbol);
        Task<IEnumerable<UnitDefinition>> GetAllAsync();
        Task<IEnumerable<UnitDefinition>> GetByCategoryAsync(UnitCategory category);
        Task<IEnumerable<UnitCategory>> GetCategoriesAsync();
    }
}

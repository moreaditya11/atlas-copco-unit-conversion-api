using System.Threading.Tasks;
using UnitConversion.API.Models;

namespace UnitConversion.API.Services
{
    public interface IConversionService
    {
        Task<ConversionResult> ConvertAsync(double value, string fromSymbol, string toSymbol);
    }
}

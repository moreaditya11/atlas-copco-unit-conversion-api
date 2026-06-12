using UnitConversion.API.Models;

namespace UnitConversion.API.Converters
{
    public interface IUnitConverter
    {
        double Convert(double value, UnitDefinition fromUnit, UnitDefinition toUnit);
    }
}

using System;
using UnitConversion.API.Models;

namespace UnitConversion.API.Converters
{
    public class LinearUnitConverter : IUnitConverter
    {
        public double Convert(double value, UnitDefinition fromUnit, UnitDefinition toUnit)
        {
            if (fromUnit == null) throw new ArgumentNullException(nameof(fromUnit));
            if (toUnit == null) throw new ArgumentNullException(nameof(toUnit));

            if (fromUnit.Category != toUnit.Category)
            {
                throw new ArgumentException($"Cannot convert between different categories: '{fromUnit.Category}' and '{toUnit.Category}'.");
            }

            if (fromUnit.FactorToBase <= 0)
            {
                throw new ArgumentException($"Invalid conversion factor for source unit '{fromUnit.Symbol}': {fromUnit.FactorToBase}. Must be greater than 0.");
            }
            if (toUnit.FactorToBase <= 0)
            {
                throw new ArgumentException($"Invalid conversion factor for target unit '{toUnit.Symbol}': {toUnit.FactorToBase}. Must be greater than 0.");
            }

            // Convert value to the base unit first, then to the target unit
            double valueInBase = value * fromUnit.FactorToBase;
            return valueInBase / toUnit.FactorToBase;
        }
    }
}

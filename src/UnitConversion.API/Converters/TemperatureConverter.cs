using System;
using UnitConversion.API.Models;

namespace UnitConversion.API.Converters
{
    public class TemperatureConverter : IUnitConverter
    {
        public double Convert(double value, UnitDefinition fromUnit, UnitDefinition toUnit)
        {
            if (fromUnit == null) throw new ArgumentNullException(nameof(fromUnit));
            if (toUnit == null) throw new ArgumentNullException(nameof(toUnit));

            if (fromUnit.Category != UnitCategory.Temperature || toUnit.Category != UnitCategory.Temperature)
            {
                throw new ArgumentException("Both units must belong to the Temperature category.");
            }

            // Validate absolute zero first
            ValidateAbsoluteZero(value, fromUnit.Symbol);

            // Convert source unit to Celsius (Base)
            double celsiusValue = ConvertToCelsius(value, fromUnit.Symbol);

            // Convert Celsius to target unit
            double result = ConvertFromCelsius(celsiusValue, toUnit.Symbol);

            return result;
        }

        private static double ConvertToCelsius(double value, string symbol)
        {
            return symbol.ToUpperInvariant() switch
            {
                "C" => value,
                "F" => (value - 32.0) * 5.0 / 9.0,
                "K" => value - 273.15,
                _ => throw new ArgumentException($"Unsupported temperature unit: '{symbol}'")
            };
        }

        private static double ConvertFromCelsius(double celsius, string symbol)
        {
            return symbol.ToUpperInvariant() switch
            {
                "C" => celsius,
                "F" => celsius * 9.0 / 5.0 + 32.0,
                "K" => celsius + 273.15,
                _ => throw new ArgumentException($"Unsupported temperature unit: '{symbol}'")
            };
        }

        private static void ValidateAbsoluteZero(double value, string symbol)
        {
            const double absoluteZeroC = -273.15;
            const double absoluteZeroF = -459.67;
            const double absoluteZeroK = 0.0;

            switch (symbol.ToUpperInvariant())
            {
                // We use a small epsilon tolerance or exact check. Exact check is fine.
                case "C" when value < absoluteZeroC:
                    throw new ArgumentOutOfRangeException(nameof(value), $"Temperature {value}°C is below absolute zero ({absoluteZeroC}°C).");
                case "F" when value < absoluteZeroF:
                    throw new ArgumentOutOfRangeException(nameof(value), $"Temperature {value}°F is below absolute zero ({absoluteZeroF}°F).");
                case "K" when value < absoluteZeroK:
                    throw new ArgumentOutOfRangeException(nameof(value), $"Temperature {value} K is below absolute zero ({absoluteZeroK} K).");
            }
        }
    }
}
